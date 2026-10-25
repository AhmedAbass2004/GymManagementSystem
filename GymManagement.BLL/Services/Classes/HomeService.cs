using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.ViewModels.Home;
using GymManagement.DAL.Models;
using GymManagement.DAL.Reposatories.Interfaces;

namespace GymManagement.BLL.Services.Classes
{
    public class HomeService : IHomeService
    {
        private readonly IUnitOfWork _unitOfWork;

        public HomeService(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

        public async Task<DashboardViewModel> GetKPIsAsync(CancellationToken ct)
        {
            var memberRepo = _unitOfWork.GetReposatory<Member>();
            var trainerRepo = _unitOfWork.GetReposatory<Trainer>();
            var sessionRepo = _unitOfWork.GetReposatory<Session>();
            var membershipRepo = _unitOfWork.GetReposatory<Membership>();
            var now = DateTime.Now;

            var membersCount = await memberRepo.CountAsync(ct: ct);
            var activeMembersCount = await membershipRepo.CountAsync(m => m.EndDate > now, ct);
            var trainersCount = await trainerRepo.CountAsync(ct: ct);
            var upcomingSessionsCount = await sessionRepo.CountAsync(s => s.StartTime > now, ct);
            var ongoingSessionsCount = await sessionRepo.CountAsync(
                s => s.StartTime <= now && s.EndTime > now,
                ct
            );
            var compeletedSessionsCount = await sessionRepo.CountAsync(s => s.EndTime < now, ct);

            return new DashboardViewModel
            {
                TotalMembers = membersCount,
                ActiveMembersCount = activeMembersCount,
                TrainersCount = trainersCount,
                UpcomingSessionsCount = upcomingSessionsCount,
                OngoingSessionsCount = ongoingSessionsCount,
                CompletedSessionsCount = compeletedSessionsCount,
            };
        }
    }
}
