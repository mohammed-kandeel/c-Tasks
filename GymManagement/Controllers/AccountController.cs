using GymManagement.Entities.Identity;
using GymManagement.MailHelper;
using GymManagement.Services.Interfaces;
using GymManagement.ViewModels.Account;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
namespace GymManagement.Controllers;

public class AccountController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IMailService _mailService;

    public AccountController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IMailService mailService
        )
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _mailService = mailService;
    }


    #region Login
    [HttpGet]
    public IActionResult Login() => View();

    [HttpPost, AutoValidateAntiforgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid) return View(model);

        var user = await _userManager.FindByEmailAsync(model.Email);

        if (user is not null)
        {
            //check the pass
            //Succeed -- > Generate cookie
            //password wrong
            //account lock

            var result = await _signInManager.PasswordSignInAsync(user, model.Password,
                model.RememberMe, lockoutOnFailure: true);

            if (result.Succeeded)
                return RedirectToAction(
                    nameof(HomeController.Index),
                    nameof(HomeController).Replace("Controller", ""));

            if (result.IsLockedOut)
            {
                ModelState.AddModelError("", "Account locaked , Try again later");
                return View(model);
            }
        }
        ModelState.AddModelError("", "Invalid email or password");
        return View(model);
    }
    #endregion

    #region Logout
    [HttpPost, Authorize, AutoValidateAntiforgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction(nameof(Login));
    }
    #endregion

    #region AccessDenied
    [HttpGet, AllowAnonymous]
    public IActionResult AccessDenied() => View();
    #endregion

    #region ForgetPassword
    [HttpGet]
    public IActionResult ForgetPassword() => View();

    [HttpPost, AutoValidateAntiforgeryToken]
    public async Task<IActionResult> ForgetPassword(ForgetPasswordViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid) return View(model);

        //check if email exist or not [exist -- > send reset pass link)
        var user = await _userManager.FindByEmailAsync(model.Email);

        if (user is not null)
        {
            // BaseUrl/Account/ResetPassword?email=mohamedkandeel044@gmail.com&token=9s887af0ssbdjsjdf
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);

            // Request.Scheme  for base url and http or https
            var resetUrl = Url.Action("ResetPassword", "Account", new { email = model.Email, token }, Request.Scheme);

            // Send email to user[Reset password link]
            await _mailService.SendEmailAsync(new Email
            {
                To = model.Email,
                Subject = "Reset Your Password",
                Body = EmailTemplate.ResetPassword(user.FirstName, resetUrl!)
            }, ct);
        }
        return RedirectToAction(nameof(CheckYourInbox));
    }


    [HttpGet]
    public IActionResult CheckYourInbox() => View();
    #endregion

    #region ResetPassword
    [HttpGet]
    public IActionResult ResetPassword(string email, string token)
    {
        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(token))
            return BadRequest();

        return View(new ResetPasswordViewModel
        {
            Email = email,
            Token = token
        });
    }

    [HttpPost]
    public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid) return View(model);
        var user = await _userManager.FindByEmailAsync(model.Email);
        if (user is null) return RedirectToAction(nameof(Login));

        var result = await _userManager.ResetPasswordAsync(user, model.Token, model.NewPassword);
        if (result.Succeeded)
        {
            TempData["SuccessMessage"] = "Password changed , please login";
            return RedirectToAction(nameof(Login));
        }
        foreach (var error in result.Errors)
            ModelState.AddModelError("", error.Description);
        return View(model);
    }

    #endregion
}
