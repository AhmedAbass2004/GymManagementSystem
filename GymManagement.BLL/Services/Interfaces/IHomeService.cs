using GymManagement.BLL.ViewModels.Home;

namespace GymManagement.BLL.Services.Interfaces
{
    public interface IHomeService
    {
        public Task<DashboardViewModel> GetKPIsAsync(CancellationToken ct);
    }
}
