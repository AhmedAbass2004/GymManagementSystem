namespace GymManagement.BLL.ViewModels.Home
{
    public class DashboardViewModel
    {
        public int TotalMembers { get; set; }
        public int ActiveMembersCount { get; set; }
        public int TrainersCount { get; set; }
        public int UpcomingSessionsCount { get; set; }
        public int OngoingSessionsCount { get; set; }
        public int CompletedSessionsCount { get; set; }
    }
}
