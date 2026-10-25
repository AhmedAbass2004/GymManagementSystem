using AutoMapper;
using GymManagement.BLL.Common;
using GymManagement.BLL.Services.Attachments;
using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.ViewModels.Members;
using GymManagement.DAL.Models;
using GymManagement.DAL.Reposatories.Interfaces;

namespace GymManagement.BLL.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IAttachmentService _attachmentService;
        private readonly string _photosFolder = "MembersPhotos";

        public MemberService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IAttachmentService attachmentService
        )
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _attachmentService = attachmentService;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(
            CancellationToken ct = default
        )
        {
            var members = await _unitOfWork.GetReposatory<Member>().GetAllAsync(ct: ct);

            if (members == null)
                return [];

            var result = members.Select(m => new MemberViewModel
            {
                Id = m.Id,
                Name = m.Name,
                Photo = m.Photo,
                Email = m.Email,
                Phone = m.Phone,
                Gender = m.Gender.ToString(),
            });
            return result;
        }

        public async Task<Result> CreateMemberAsync(
            CreateMemberViewModel createMemberViewModel,
            CancellationToken ct = default
        )
        {
            var memberRepo = _unitOfWork.GetReposatory<Member>();

            bool emailExists = await memberRepo.AnyAsync(
                m => m.Email == createMemberViewModel.Email,
                ct
            );

            bool phoneExists = await memberRepo.AnyAsync(
                m => m.Phone == createMemberViewModel.Phone,
                ct
            );

            if (emailExists)
                return Result.Fail("Email already exist");
            if (phoneExists)
                return Result.Fail("Phone number already exist");

            var uploadResult = await _attachmentService.UploadAsync(
                createMemberViewModel.PhotoFile.OpenReadStream(),
                _photosFolder,
                createMemberViewModel.PhotoFile.FileName,
                ct
            );

            if (!uploadResult.success)
            {
                return Result.Fail(uploadResult.errorMessage!);
            }

            var storedPhotoName = uploadResult.value;

            var member = _mapper.Map<Member>(createMemberViewModel);
            member.Photo = storedPhotoName;

            memberRepo.Add(member);
            var result = await _unitOfWork.SaveChangesAsync(ct);
            if (result > 0)
                return Result.Ok();
            else
            {
                _attachmentService.Delete(_photosFolder, storedPhotoName!);
                return Result.Fail("Failed to delete user");
            }
        }

        public async Task<MemberViewModel?> GetMemberDetialsAsync(
            int id,
            CancellationToken ct = default
        )
        {
            var member = await _unitOfWork.GetReposatory<Member>().GetByIdAsync(id, ct);

            if (member == null)
                return null;

            var model = new MemberViewModel
            {
                Id = member.Id,
                Name = member.Name,
                Photo = member.Photo,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender.ToString(),
                DateOfBirth = member.DateOfBirth.ToShortDateString(),
                Address =
                    $"{member.Address?.BuildingNumber} - {member.Address?.Street} - {member.Address?.City}",
            };

            var activeMembership = await _unitOfWork
                .GetReposatory<Membership>()
                .FindFirstOrDefaultAsync(m => m.MemberId == id && m.EndDate > DateTime.Now, ct: ct);

            if (activeMembership != null)
            {
                var plan = await _unitOfWork
                    .GetReposatory<Plan>()
                    .GetByIdAsync(activeMembership.PlanId, ct);
                model.PlanName = plan?.Name;
                model.MembershipStartDate = activeMembership.CreatedAt.ToShortDateString();
                model.MembershipEndDate = activeMembership.EndDate.ToShortDateString();
            }

            return model;
        }

        public async Task<HealthRecordViewModel?> GetMemberHealthRecordAsync(
            int memberId,
            CancellationToken ct = default
        )
        {
            var record = await _unitOfWork
                .GetReposatory<HealthRecord>()
                .FindFirstOrDefaultAsync(hr => hr.MemberId == memberId, ct: ct);

            if (record == null)
                return null;

            return new HealthRecordViewModel
            {
                Height = record.Height,
                Weight = record.Weight,
                BloodType = record.BloodType,
                Note = record.Note,
            };
        }

        public async Task<MemberToUpdateViewModel?> GetMemberToUpdateAsync(
            int id,
            CancellationToken ct = default
        )
        {
            var member = await _unitOfWork.GetReposatory<Member>().GetByIdAsync(id);
            if (member == null)
                return null;

            return new MemberToUpdateViewModel
            {
                Name = member.Name,
                Photo = member.Photo,
                Email = member.Email,
                Phone = member.Phone,
                City = member.Address.City,
                Street = member.Address.Street,
                BuildingNumber = member.Address.BuildingNumber,
            };
        }

        public async Task<bool> UpdateMemberAsync(
            int id,
            MemberToUpdateViewModel model,
            CancellationToken ct = default
        )
        {
            var memberRepo = _unitOfWork.GetReposatory<Member>();

            var member = await memberRepo.GetByIdAsync(id, ct);
            if (member == null)
                return false;

            bool isEmailExist = await memberRepo.AnyAsync(m =>
                m.Email == model.Email && m.Id != id
            );
            bool isPhoneExist = await memberRepo.AnyAsync(m =>
                m.Phone == model.Phone && m.Id != id
            );

            if (isEmailExist || isPhoneExist)
                return false;

            member.Email = model.Email;
            member.Phone = model.Phone;
            member.Address.Street = model.Street;
            member.Address.City = model.City;
            member.Address.BuildingNumber = model.BuildingNumber;
            member.UpdatedAt = DateTime.Now;

            memberRepo.Update(member);
            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result > 0;
        }

        public async Task<Result> DeleteMemberAsync(int id, CancellationToken ct = default)
        {
            var member = await _unitOfWork.GetReposatory<Member>().GetByIdAsync(id, ct);
            if (member == null)
                return Result.NotFound("Member is not found");

            var hasActiveBookings = await _unitOfWork
                .GetReposatory<Booking>()
                .AnyAsync(b => b.MemberId == id && b.Session.EndTime > DateTime.Now, ct: ct);
            if (hasActiveBookings)
                return Result.Fail("Cannot delete a member with active bookings");

            var deleteResult = _attachmentService.Delete(_photosFolder, member.Photo!);
            if (!deleteResult.success)
                return Result.Fail(deleteResult.errorMessage!);

            _unitOfWork.GetReposatory<Member>().Delete(member);
            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result > 0 ? Result.Ok() : Result.Fail("Failed to delete member");
        }
    }
}
