using System.ComponentModel.DataAnnotations;

namespace Gym.ViewModels.Plan
{
    public class EditPlanViewModel
    {
        public string Name { get; set; }
        [Display(Name = "Price (EGP)")]
        public decimal Price { get; set; }
        [Required(ErrorMessage = "Description is required.")]
        public string Description { get; set; }
        [Range(1,365)]
        [Required(ErrorMessage = "Duration is required.")]
        public int Duration { get; set; }
    }
}
