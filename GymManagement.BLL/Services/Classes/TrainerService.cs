using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.ViewModels.Trainers;
using GymManagement.DAL.Models;
using GymManagement.DAL.Reposatories.Interfaces;

namespace GymManagement.BLL.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly IUnitOfWork _unitOfWork;

        public TrainerService(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

        public async Task<bool> CreateTrainerAsync(
            CreateTrainerViewModel model,
            CancellationToken ct = default
        )
        {
            var trainerRepo = _unitOfWork.GetReposatory<Trainer>();

            bool isEmailExist = await trainerRepo.AnyAsync(t => t.Email == model.Email, ct);
            bool isPhoneExist = await trainerRepo.AnyAsync(t => t.Phone == model.Phone, ct);

            if (isEmailExist || isPhoneExist)
                return false;

            var trainer = new Trainer
            {
                Name = model.Name,
                Email = model.Email,
                Phone = model.Phone,
                DateOfBirth = model.DateOfBirth,
                Gender = model.Gender,
                Address = new Address
                {
                    BuildingNumber = model.BuildingNumber,
                    City = model.City,
                    Street = model.Street,
                },
                Specialty = model.Specialty,
            };

            trainerRepo.Add(trainer);
            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result > 0;
        }

        public async Task<bool> DeleteTrainerAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _unitOfWork.GetReposatory<Trainer>().GetByIdAsync(id, ct);
            if (trainer == null)
                return false;

            bool hasScheduledSessions = await _unitOfWork
                .GetReposatory<Session>()
                .AnyAsync(s => s.TrainerId == id && s.EndTime > DateTime.Now, ct);

            if (hasScheduledSessions)
                return false;

            _unitOfWork.GetReposatory<Trainer>().Delete(trainer);
            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result > 0;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(
            CancellationToken ct = default
        )
        {
            var trainers = await _unitOfWork.GetReposatory<Trainer>().GetAllAsync(ct: ct);
            if (trainers == null)
            {
                return [];
            }

            return trainers.Select(t => new TrainerViewModel
            {
                Id = t.Id,
                Name = t.Name,
                Email = t.Email,
                Phone = t.Phone,
                Specialty = t.Specialty.ToString(),
            });
        }

        public async Task<TrainerViewModel?> GetTrainerDetailsAsync(
            int id,
            CancellationToken ct = default
        )
        {
            var trainer = await _unitOfWork.GetReposatory<Trainer>().GetByIdAsync(id, ct);
            if (trainer == null)
                return null;

            return new TrainerViewModel
            {
                Name = trainer.Name,
                Email = trainer.Email,
                Phone = trainer.Phone,
                Specialty = $" {trainer.Specialty} Trainer",
                DateOfBirth = trainer.DateOfBirth.ToShortDateString(),
                Address =
                    $"{trainer.Address?.BuildingNumber} - {trainer.Address?.Street} - {trainer.Address?.City}",
            };
        }

        public async Task<TrainerToUpdateViewModel?> GetTrainerToUpdateAsync(
            int id,
            CancellationToken ct = default
        )
        {
            var trainer = await _unitOfWork.GetReposatory<Trainer>().GetByIdAsync(id, ct);
            if (trainer == null)
                return null;

            return new TrainerToUpdateViewModel
            {
                Email = trainer.Email,
                Phone = trainer.Phone,
                BuildingNumber = trainer.Address.BuildingNumber,
                Street = trainer.Address.Street,
                City = trainer.Address.City,
                Specialty = trainer.Specialty,
            };
        }

        public async Task<bool> UpdateTrainerAsync(
            int id,
            TrainerToUpdateViewModel model,
            CancellationToken ct = default
        )
        {
            var trainerRepo = _unitOfWork.GetReposatory<Trainer>();

            var trainer = await trainerRepo.GetByIdAsync(id, ct);
            if (trainer == null)
                return false;

            bool isEmailExist = await trainerRepo.AnyAsync(
                t => t.Email == model.Email && t.Id != id,
                ct
            );
            bool isPhoneExist = await trainerRepo.AnyAsync(
                t => t.Phone == model.Phone && t.Id != id,
                ct
            );

            if (isEmailExist || isPhoneExist)
                return false;

            trainer.Email = model.Email;
            trainer.Phone = model.Phone;
            trainer.Address.BuildingNumber = model.BuildingNumber;
            trainer.Address.Street = model.Street;
            trainer.Address.City = model.City;
            trainer.Specialty = model.Specialty;
            trainer.UpdatedAt = DateTime.Now;

            trainerRepo.Update(trainer);
            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result > 0;
        }
    }
}
