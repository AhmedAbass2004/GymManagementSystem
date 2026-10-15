using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.ViewModels.Trainers;
using GymManagement.DAL.Models;
using GymManagement.DAL.Reposatories.Interfaces;

namespace GymManagement.BLL.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly IGenericReposatory<Trainer> _trainerRepo;
        private readonly IGenericReposatory<Session> _sessionRepo;

        public TrainerService(
            IGenericReposatory<Trainer> trainerRepo,
            IGenericReposatory<Session> sessionRepo
        )
        {
            _trainerRepo = trainerRepo;
            _sessionRepo = sessionRepo;
        }

        public async Task<bool> CreateTrainerAsync(
            CreateTrainerViewModel model,
            CancellationToken ct = default
        )
        {
            bool isEmailExist = await _trainerRepo.AnyAsync(t => t.Email == model.Email, ct);
            bool isPhoneExist = await _trainerRepo.AnyAsync(t => t.Phone == model.Phone, ct);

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

            var result = await _trainerRepo.AddAsync(trainer, ct);
            return result > 0;
        }

        public async Task<bool> DeleteTrainerAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepo.GetByIdAsync(id, ct);
            if (trainer == null)
                return false;

            bool hasScheduledSessions = await _sessionRepo.AnyAsync(
                s => s.TrainerId == id && s.EndTime > DateTime.Now,
                ct
            );

            if (hasScheduledSessions)
                return false;

            var result = await _trainerRepo.DeleteAsync(trainer, ct);
            return result > 0;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(
            CancellationToken ct = default
        )
        {
            var trainers = await _trainerRepo.GetAllAsync(ct: ct);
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
            var trainer = await _trainerRepo.GetByIdAsync(id, ct);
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
            var trainer = await _trainerRepo.GetByIdAsync(id, ct);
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
            var trainer = await _trainerRepo.GetByIdAsync(id, ct);
            if (trainer == null)
                return false;

            bool isEmailExist = await _trainerRepo.AnyAsync(
                t => t.Email == model.Email && t.Id != id,
                ct
            );
            bool isPhoneExist = await _trainerRepo.AnyAsync(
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

            var result = await _trainerRepo.UpdateAsync(trainer, ct);
            return result > 0;
        }
    }
}
