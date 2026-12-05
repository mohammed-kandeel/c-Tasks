using System.ComponentModel.DataAnnotations;

namespace GymManagement.ViewModels.Plan;

public class UpdatePlanViewModel
{
    [Display(Name = "Plan")]
    public string PlanName { get; set; } = default!;
    
    [Required(ErrorMessage = "Description is required")]
    [StringLength(200, MinimumLength = 5, ErrorMessage = "Description must be between 5 and 200 chars")]
    public string Description { get; set; } = default!;
    
    [Required(ErrorMessage = "Duration Days is required")]
    [Range(1, 265, ErrorMessage = "Duration Days must be between 1 and 365 days")]
    [Display(Name = "Duration (days)")]
    public int DurationDays { get; set; }
    
    [Required(ErrorMessage = "Price Days is required")]
    [Range(0.01, 10000, ErrorMessage = "Duration Days must be greater than 0  ")]
    [Display(Name ="Price (EGY)")]
    public decimal Price { get; set; }
}
