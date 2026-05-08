using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PharmacySystem.Web.Models;
using PharmacySystem.Domain.Interfaces;
using PharmacySystem.Domain.Entities;

using Microsoft.AspNetCore.Identity.UI.Services;

namespace PharmacySystem.Web.Controllers;

public class AccountController : Controller
{
    private readonly SignInManager<IdentityUser> _signInManager;
    private readonly UserManager<IdentityUser> _userManager;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEmailSender _emailSender;
    

    public AccountController(
        SignInManager<IdentityUser> signInManager, 
        UserManager<IdentityUser> userManager, 
        IUnitOfWork unitOfWork, 
        IEmailSender emailSender)
    {
        _signInManager = signInManager;
        _userManager = userManager;
        _unitOfWork = unitOfWork;
        _emailSender = emailSender;
    }


    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        if (ModelState.IsValid)
        {
            var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, lockoutOnFailure: true);
            if (result.Succeeded)
            {
                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    return Redirect(returnUrl);
                return RedirectToAction("Index", "Home");
            }
            if (result.IsLockedOut)
            {
                ModelState.AddModelError(string.Empty, "تم تعطيل الحساب. يرجى التواصل مع الإدارة أو المحاولة لاحقًا.");
                return View(model);
            }
            ModelState.AddModelError(string.Empty, "البريد الإلكتروني أو كلمة المرور غير صحيحة. يرجى المحاولة مرة أخرى.");
        }
        return View(model);
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (ModelState.IsValid)
        {
            var user = new IdentityUser { UserName = model.Email, Email = model.Email, PhoneNumber = model.PhoneNumber };
            var result = await _userManager.CreateAsync(user, model.Password);
            if (result.Succeeded)
            {
                // Create UserProfile with full data
                var profile = new UserProfile
                {
                    UserId = user.Id,
                    FullNameAr = model.FullNameAr,
                    NationalId = model.NationalId,
                    Gender = model.Gender,
                    DateOfBirth = model.BirthDate,
                    UserType = UserType.PublicUser,
                    IsActive = true,
                    CreatedAt = DateTime.Now,
                    CountryAr = model.CountryAr,
                    CityAr = model.CityAr,
                    AddressAr = model.AddressAr
                };
                await _unitOfWork.UserProfiles.AddAsync(profile);
                await _unitOfWork.CompleteAsync();

                await _signInManager.SignInAsync(user, isPersistent: false);
                TempData["SuccessMessage"] = "مرحباً بك! تم إنشاء حسابك بنجاح وتم تسجيل الدخول.";
                return RedirectToAction("Index", "Home");
            }
            foreach (var error in result.Errors) AddIdentityErrors(error);
        }
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = "يرجى التأكد من البيانات المدخلة لتغيير كلمة المرور.";
            return RedirectToAction("Index", "Profile");
        }

        var user = await _userManager.GetUserAsync(User);
        if (user == null) return NotFound();

        var changePasswordResult = await _userManager.ChangePasswordAsync(user, model.OldPassword, model.NewPassword);
        if (!changePasswordResult.Succeeded)
        {
            foreach (var error in changePasswordResult.Errors)
            {
                var arabicMessage = error.Code switch
                {
                    "PasswordMismatch" => "كلمة المرور الحالية غير صحيحة.",
                    _ => error.Description
                };
                ModelState.AddModelError(string.Empty, arabicMessage);
                TempData["ErrorMessage"] = arabicMessage;
            }
            return RedirectToAction("Index", "Profile");
        }

        await _signInManager.RefreshSignInAsync(user);
        TempData["SuccessMessage"] = "تم تغيير كلمة المرور بنجاح.";
        return RedirectToAction("Index", "Profile");
    }

    private void AddIdentityErrors(IdentityError error)
    {
        var arabicMessage = error.Code switch
        {
            "DuplicateUserName" => "هذا البريد الإلكتروني مستخدم بالفعل.",
            "DuplicateEmail" => "هذا البريد الإلكتروني مستخدم بالفعل.",
            "PasswordTooShort" => "كلمة المرور قصيرة جداً. الحد الأدنى 8 أحرف.",
            "PasswordRequiresDigit" => "يجب أن تحتوي كلمة المرور على رقم واحد على الأقل.",
            "PasswordRequiresNonAlphanumeric" => "يجب أن تحتوي كلمة المرور على رمز خاص.",
            "PasswordRequiresUpper" => "يجب أن تحتوي كلمة المرور على حرف كبير.",
            "PasswordRequiresLower" => "يجب أن تحتوي كلمة المرور على حرف صغير.",
            "InvalidEmail" => "البريد الإلكتروني غير صالح.",
            "PasswordMismatch" => "كلمة المرور الحالية غير صحيحة.",
            _ => error.Description
        };
        ModelState.AddModelError(string.Empty, arabicMessage);
    }

    [HttpGet]
    public IActionResult ForgotPassword() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
    {
        if (ModelState.IsValid)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null) return View("ForgotPasswordConfirmation");

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var callbackUrl = Url.Action("ResetPassword", "Account", new { token, email = user.Email }, Request.Scheme);
            
            await _emailSender.SendEmailAsync(model.Email, "إعادة تعيين كلمة المرور",
                $"يرجى إعادة تعيين كلمة مرورك عن طريق <a href='{callbackUrl}'>الضغط هنا</a>.");

            return View("ForgotPasswordConfirmation");
        }
        return View(model);
    }

    [HttpGet]
    public IActionResult ForgotPasswordConfirmation() => View();

    [HttpGet]
    public IActionResult ResetPassword(string? token = null, string? email = null)
    {
        if (token == null || email == null) return BadRequest("التوكن أو البريد الإلكتروني مفقود.");
        return View(new ResetPasswordViewModel { Token = token, Email = email });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var user = await _userManager.FindByEmailAsync(model.Email);
        if (user == null) return RedirectToAction(nameof(ResetPasswordConfirmation));

        var result = await _userManager.ResetPasswordAsync(user, model.Token, model.Password);
        if (result.Succeeded) return RedirectToAction(nameof(ResetPasswordConfirmation));

        foreach (var error in result.Errors) AddIdentityErrors(error);
        return View(model);
    }

    [HttpGet]
    public IActionResult ResetPasswordConfirmation() => View();

    [HttpGet]
    public IActionResult AccessDenied()
    {
        return View();
    }
}


