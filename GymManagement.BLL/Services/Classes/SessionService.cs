using AutoMapper;
using GymManagement.BLL.Common;
using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.ViewModels.Sessions;
using GymManagement.DAL.Models;
using GymManagement.DAL.Reposatories.Interfaces;

namespace GymManagement.BLL.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public SessionService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<SessionViewModel>> GetAllSessionAsync(CancellationToken ct)
        {
            var sessions = await _unitOfWork.SessionRepo.GetAllSessionsWithTrainersAndCategries(
                ct: ct
            );
            if (sessions is null)
                return [];

            var models = _mapper.Map<IEnumerable<SessionViewModel>>(sessions);

            foreach (var model in models)
            {
                model.BookingNumber = await _unitOfWork
                    .GetReposatory<Booking>()
                    .CountAsync(b => b.SessionId == model.Id);
            }

            return models;
        }

        public async Task<Result> CreateNewSessionAsync(
            CreateSessionViewModel model,
            CancellationToken ct
        )
        {
            if (model.StartTime >= model.EndTime)
                return Result.Validation("End time must be after Start time");

            if (model.StartTime < DateTime.Now)
                return Result.Validation("Start date must be in the future");

            var trainer = await _unitOfWork
                .GetReposatory<Trainer>()
                .GetByIdAsync(model.TrainerId, ct);
            if (trainer is null)
                return Result.NotFound("Trainer is not Found");

            var category = await _unitOfWork
                .GetReposatory<Category>()
                .GetByIdAsync(model.CategoryId, ct);
            if (category is null)
                return Result.NotFound("Category is not Found");

            if (!Enum.TryParse<Specialty>(category.CategoryName, out var categorySpecialty))
                return Result.Validation("Category is not Valid");

            if (trainer.Specialty != categorySpecialty)
                return Result.Validation("Trainer can't be assign with Category");

            var session = _mapper.Map<Session>(model);
            _unitOfWork.SessionRepo.Add(session);

            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result > 0 ? Result.Ok() : Result.Fail("Failed to Add Session");
        }

        public async Task<IEnumerable<TrainerSelectViewModel>> GetAllTrainersToSelectAsync(
            CancellationToken ct
        )
        {
            var trainers = await _unitOfWork.GetReposatory<Trainer>().GetAllAsync(ct: ct);
            if (trainers is null)
                return [];

            var models = _mapper.Map<IEnumerable<TrainerSelectViewModel>>(trainers);
            return models;
        }

        public async Task<IEnumerable<CategorySelectViewModel>> GetAllCategoriesToSelectAsync(
            CancellationToken ct
        )
        {
            var categories = await _unitOfWork.GetReposatory<Category>().GetAllAsync(ct: ct);
            if (categories is null)
                return [];

            var models = _mapper.Map<IEnumerable<CategorySelectViewModel>>(categories);
            return models;
        }

        public async Task<SessionViewModel?> GetSessionDetails(int id, CancellationToken ct)
        {
            var session = await _unitOfWork.SessionRepo.GetSessionWithTrainerAndCategry(id, ct);
            if (session is null)
                return null;

            return _mapper.Map<SessionViewModel>(session);
        }

        public async Task<Result<SessionToUpdateVeiwModel>> GetSessionToUpdateAsync(
            int id,
            CancellationToken ct
        )
        {
            var session = await _unitOfWork.SessionRepo.GetSessionWithTrainerAndCategry(id, ct);
            if (session is null)
                return Result<SessionToUpdateVeiwModel>.NotFound("Session is Not Found");

            if (session.StartTime < DateTime.Now)
                return Result<SessionToUpdateVeiwModel>.Fail(
                    "Only Upcoming sessions can be updated"
                );

            var model = _mapper.Map<SessionToUpdateVeiwModel>(session);
            return Result<SessionToUpdateVeiwModel>.Ok(model);
        }

        public async Task<Result> UpdateSessionAsync(
            int id,
            SessionToUpdateVeiwModel model,
            CancellationToken ct
        )
        {
            if (model.StartTime < DateTime.Now)
                return Result.Validation("Only Upcoming sessions can be updated");

            if (model.StartTime >= model.EndTime)
                return Result.Validation("End time must still be after Start time");

            var session = await _unitOfWork.SessionRepo.GetByIdAsync(id, ct);
            if (session is null)
                return Result.NotFound("Session is not found");

            var category = await _unitOfWork
                .GetReposatory<Category>()
                .GetByIdAsync(session.CategoryId, ct);
            if (category is null)
                return Result.NotFound("Category is not Found");

            var trainer = await _unitOfWork
                .GetReposatory<Trainer>()
                .GetByIdAsync(model.TrainerId, ct);
            if (trainer is null)
                return Result.NotFound("Trainer is not Found");

            if (!Enum.TryParse<Specialty>(category.CategoryName, out var categorySpecialty))
                return Result.Validation("Category is not Valid");

            if (trainer.Specialty != categorySpecialty)
                return Result.Validation("Trainer can't be assign with this Category");

            _mapper.Map(model, session);
            session.UpdatedAt = DateTime.Now;

            _unitOfWork.SessionRepo.Update(session);

            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result > 0 ? Result.Ok() : Result.Fail("Failed to Update Session");
        }

        public async Task<Result> DeleteSessionAsync(int id, CancellationToken ct)
        {
            var session = await _unitOfWork.SessionRepo.GetByIdAsync(id, ct);

            if (session is null)
                return Result.NotFound("Session is Not Found");

            if (session.StartTime <= DateTime.Now && session.EndTime > DateTime.Now)
                return Result.Validation("Cannot delete an Ongoing session");

            var bookingCount = await _unitOfWork
                .GetReposatory<Booking>()
                .CountAsync(b => b.SessionId == b.Id, ct);

            _unitOfWork.SessionRepo.Delete(session);
            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result > 0 ? Result.Ok() : Result.Fail("Failed to delete Session");
        }
    }
}
