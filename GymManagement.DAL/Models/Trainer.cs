namespace GymManagement.DAL.Models
{
    public class Trainer : GymUser
    {
        public Specialty Specialty { get; set; } = default!;

        public ICollection<Session> Sessions { get; set; } = default!;
    }

    public enum Specialty
    {
        GeneralFitness = 1,
        Yoga,
        Boxing,
        CrossFit,
    }
}
