using System.ComponentModel.DataAnnotations;
namespace GymManagement.ViewModels.Account;

public class ForgetPasswordViewModel
{
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Entur a valid email address")]
    public string Email { get; set; } = default!;
}
