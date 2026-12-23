using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace GymManagement.ViewModels.Account;

public class ResetPasswordViewModel
{
    public string Token { get; set; } = default!;
    public string Email { get; set; } = default!;

    [Required(ErrorMessage = "New password is required")]
    [DataType(DataType.Password)]
    [Display(Name = "New Password")]
    public string NewPassword { get; set; } = default!;

    [Required(ErrorMessage = "Confirm password is required")]
    [DataType(DataType.Password)]
    [Display(Name = "Confirm Password")]
    [Compare(nameof(NewPassword), ErrorMessage = "Passwords don't match")]
    public string ConfirmPassword { get; set; } = default!;



}
