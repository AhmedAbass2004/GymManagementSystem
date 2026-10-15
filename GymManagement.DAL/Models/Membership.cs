namespace GymManagement.DAL.Models
{
    public class Membership : BaseEntity
    {
        public DateTime EndDate { get; set; }

        public int MemberId { get; set; }
        public Member Member { get; set; } = default!;

        public int PlanId { get; set; }
        public Plan Plan { get; set; } = default!;
    }
}
