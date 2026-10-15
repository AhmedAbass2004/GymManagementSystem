using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.ViewModels.Members;
using GymManagement.DAL.Models;
using GymManagement.DAL.Reposatories.Interfaces;

namespace GymManagement.BLL.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IGenericReposatory<Member> _memberRepo;
        private readonly IGenericReposatory<Membership> _membershipRepo;
        private readonly IGenericReposatory<Plan> _planRepo;
        private readonly IGenericReposatory<HealthRecord> _healthRecordRepo;
        private readonly IGenericReposatory<Booking> _bookingRepo;

        public MemberService(
            IGenericReposatory<Member> memberRepo,
            IGenericReposatory<Membership> membershipRepo,
            IGenericReposatory<Plan> planRepo,
            IGenericReposatory<HealthRecord> healthRecordRepo,
            IGenericReposatory<Booking> bookingRepo
        )
        {
            _memberRepo = memberRepo;
            _membershipRepo = membershipRepo;
            _planRepo = planRepo;
            _healthRecordRepo = healthRecordRepo;
            _bookingRepo = bookingRepo;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(
            CancellationToken ct = default
        )
        {
            var members = await _memberRepo.GetAllAsync(ct: ct);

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

        public async Task<bool> CreateMemberAsync(
            CreateMemberViewModel createMemberViewModel,
            CancellationToken ct = default
        )
        {
            bool emailExists = await _memberRepo.AnyAsync(
                m => m.Email == createMemberViewModel.Email,
                ct
            );

            bool phoneExists = await _memberRepo.AnyAsync(
                m => m.Phone == createMemberViewModel.Phone,
                ct
            );

            if (emailExists || phoneExists)
                return false;

            var member = new Member
            {
                Name = createMemberViewModel.Name,
                Email = createMemberViewModel.Email,
                Phone = createMemberViewModel.Phone,
                DateOfBirth = createMemberViewModel.DateOfBirth,
                Gender = createMemberViewModel.Gender,
                Address = new Address
                {
                    BuildingNumber = createMemberViewModel.BuildingNumber,
                    City = createMemberViewModel.City,
                    Street = createMemberViewModel.Street,
                },
                HealthRecord = new HealthRecord
                {
                    BloodType = createMemberViewModel.HealthRecordViewModel.BloodType,
                    Height = createMemberViewModel.HealthRecordViewModel.Height,
                    Weight = createMemberViewModel.HealthRecordViewModel.Weight,
                    Note = createMemberViewModel.HealthRecordViewModel.Note,
                },
            };
            var result = await _memberRepo.AddAsync(member, ct);
            return result > 0;
        }

        public async Task<MemberViewModel?> GetMemberDetialsAsync(
            int id,
            CancellationToken ct = default
        )
        {
            var member = await _memberRepo.GetByIdAsync(id, ct);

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

            var activeMembership = await _membershipRepo.FindFirstOrDefaultAsync(
                m => m.MemberId == id && m.EndDate > DateTime.Now,
                ct: ct
            );

            if (activeMembership != null)
            {
                var plan = await _planRepo.GetByIdAsync(activeMembership.PlanId, ct);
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
            var record = await _healthRecordRepo.FindFirstOrDefaultAsync(
                hr => hr.MemberId == memberId,
                ct: ct
            );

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
            var member = await _memberRepo.GetByIdAsync(id);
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
            var member = await _memberRepo.GetByIdAsync(id, ct);
            if (member == null)
                return false;

            bool isEmailExist = await _memberRepo.AnyAsync(m =>
                m.Email == model.Email && m.Id != id
            );
            bool isPhoneExist = await _memberRepo.AnyAsync(m =>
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

            var result = await _memberRepo.UpdateAsync(member);
            return result > 0;
        }

        public async Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepo.GetByIdAsync(id, ct);
            if (member == null)
                return false;

            var hasActiveBookings = await _bookingRepo.AnyAsync(
                b => b.MemberId == id && b.Session.EndTime > DateTime.Now,
                ct: ct
            );
            if (hasActiveBookings)
                return false;

            var result = await _memberRepo.DeleteAsync(member, ct);
            return result > 0;
        }
    }
}
