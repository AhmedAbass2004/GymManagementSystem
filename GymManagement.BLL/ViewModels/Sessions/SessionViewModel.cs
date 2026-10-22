namespace GymManagement.BLL.ViewModels.Sessions
{
    public class SessionViewModel
    {
        public int? Id { get; set; }
        public string Description { get; set; } = default!;
        public string CategoryName { get; set; } = default!;
        public string TrainerName { get; set; } = default!;
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public int Capacity { get; set; }
        public int BookingNumber { get; set; }

        public string DateDisplay => $"{StartTime:MMM dd , yyyy}";
        public string TimeRangeDisplay => $"{StartTime:hh:mm tt} - {EndTime:hh:mm tt}";
        public TimeSpan Duration => EndTime - StartTime;
        public int AvailableSlots => Capacity - BookingNumber;
        public string Status =>
            StartTime > DateTime.Now ? "Upcoming"
            : EndTime > DateTime.Now ? "Ongoing"
            : "Completed";
    }
}
