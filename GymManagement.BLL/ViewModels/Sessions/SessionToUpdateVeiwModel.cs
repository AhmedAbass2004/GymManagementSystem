using System.ComponentModel.DataAnnotations;

namespace GymManagement.BLL.ViewModels.Sessions
{
    public class SessionToUpdateVeiwModel
    {
        [Required(ErrorMessage = "Description is required")]
        [StringLength(
            500,
            MinimumLength = 10,
            ErrorMessage = "Description must be between 10 and 500 characters"
        )]
        public string Description { get; set; } = default!;

        [Required(ErrorMessage = "Start date is required")]
        [Display(Name = "Start Date & Time")]
        public DateTime StartTime { get; set; }

        [Required(ErrorMessage = "End date is required")]
        [Display(Name = "End Date & Time")]
        public DateTime EndTime { get; set; }

        [Required(ErrorMessage = "Trainer is required")]
        [Display(Name = "Trainer")]
        public int TrainerId { get; set; }
    }
}
