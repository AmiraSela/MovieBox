using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MovieBox.Models;
using MovieBox.Models.Account;

namespace MovieBox.Controllers;

public class AccountController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;

    public AccountController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Register()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Movies");
        }

        return View();
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var email = model.Email.Trim();
        var user = new ApplicationUser
        {
            Email = email,
            UserName = email
        };
        IdentityResult createResult;
        try
        {
            createResult = await _userManager.CreateAsync(user, model.Password);
        }
        catch (DbUpdateException exception) when (
            exception.InnerException is SqliteException { SqliteExtendedErrorCode: 2067 } sqliteException
            && sqliteException.Message.Contains("AspNetUsers.NormalizedUserName", StringComparison.Ordinal))
        {
            ModelState.AddModelError(string.Empty, "Ky email është përdorur tashmë.");
            return View(model);
        }
        if (!createResult.Succeeded)
        {
            AddRegistrationErrors(ModelState, createResult);
            return View(model);
        }

        var roleResult = await _userManager.AddToRoleAsync(user, "User");
        if (!roleResult.Succeeded)
        {
            var deleteResult = await _userManager.DeleteAsync(user);
            if (!deleteResult.Succeeded)
            {
                var deletionErrors = string.Join(", ", deleteResult.Errors.Select(error => error.Code));
                throw new InvalidOperationException($"Nuk mund të anulohet regjistrimi i papërfunduar: {deletionErrors}");
            }

            AddRegistrationErrors(ModelState, roleResult);
            return View(model);
        }

        TempData["StatusMessage"] = "Llogaria u krijua me sukses. Tani mund të identifikoheni.";
        return RedirectToAction(nameof(Login));
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Movies");
        }

        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _signInManager.PasswordSignInAsync(
            model.Email.Trim(),
            model.Password,
            model.RememberMe,
            lockoutOnFailure: true);

        if (result.Succeeded)
        {
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }

            return RedirectToAction("Index", "Movies");
        }

        ModelState.AddModelError(string.Empty, "Emaili ose fjalëkalimi është i pasaktë.");
        return View(model);
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Index", "Movies");
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult AccessDenied()
    {
        return View();
    }

    private static void AddRegistrationErrors(ModelStateDictionary modelState, IdentityResult result)
    {
        var messages = result.Errors.Select(error => error.Code switch
        {
            "DuplicateEmail" or "DuplicateUserName" => "Ky email është përdorur tashmë.",
            "InvalidEmail" => "Emaili nuk është i vlefshëm.",
            "PasswordTooShort" => "Fjalëkalimi duhet të ketë të paktën 12 karaktere.",
            _ => "Regjistrimi nuk mund të përfundojë. Kontrolloni të dhënat dhe provoni përsëri."
        });

        foreach (var message in messages.Distinct())
        {
            modelState.AddModelError(string.Empty, message);
        }
    }
}
