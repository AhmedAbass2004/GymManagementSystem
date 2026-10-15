using System.ComponentModel.DataAnnotations;

namespace GymManagement.BLL.ViewModels.Plans
{
    public class PlanToUpdateViewModel
    {
        public string Name { get; set; } = default!;

        [Required(ErrorMessage = "Description is required.")]
        public string Description { get; set; } = default!;

        [Required(ErrorMessage = "Price is required.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0.")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Duration in days is required.")]
        [Range(1, 365, ErrorMessage = "Duration must be between 1 and 365 days.")]
        public int DurationDays { get; set; }
    }
}
