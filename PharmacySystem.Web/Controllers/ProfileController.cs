using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PharmacySystem.Domain.Interfaces;
using PharmacySystem.Domain.Entities;
using PharmacySystem.Web.Models;

namespace PharmacySystem.Web.Controllers;

[Authorize]
public class ProfileController : Controller
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly IUnitOfWork _unitOfWork;
    private readonly Microsoft.AspNetCore.Hosting.IWebHostEnvironment _env;

    public ProfileController(UserManager<IdentityUser> userManager, IUnitOfWork unitOfWork, Microsoft.AspNetCore.Hosting.IWebHostEnvironment env)
    {
        _userManager = userManager;
        _unitOfWork = unitOfWork;
        _env = env;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return NotFound();

        var profile = await _unitOfWork.UserProfiles.GetByIdAsync(user.Id);
        
        var model = new ProfileViewModel
        {
            FullNameAr = profile?.FullNameAr ?? "",
            NationalId = profile?.NationalId,
            DateOfBirth = profile?.DateOfBirth,
            Gender = profile?.Gender,
            PhoneNumber = profile?.PhoneNumber ?? user.PhoneNumber,
            AddressAr = profile?.AddressAr,
            CityAr = profile?.CityAr,
            CountryAr = profile?.CountryAr,
            PreferredLanguage = profile?.PreferredLanguage ?? "ar",
            ProfilePicture = profile?.ProfilePicture
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(ProfileViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var user = await _userManager.GetUserAsync(User);
        if (user == null) return NotFound();

        var profile = await _unitOfWork.UserProfiles.GetByIdAsync(user.Id);
        
        if (profile == null)
        {
            profile = new UserProfile { UserId = user.Id };
            await _unitOfWork.UserProfiles.AddAsync(profile);
        }

        profile.FullNameAr = model.FullNameAr;
        profile.FullNameAr = model.FullNameAr;
        profile.NationalId = model.NationalId;
        profile.DateOfBirth = model.DateOfBirth;
        profile.Gender = model.Gender;
        profile.PhoneNumber = model.PhoneNumber;
        profile.AddressAr = model.AddressAr;
        profile.CityAr = model.CityAr;
        profile.CountryAr = model.CountryAr;
        profile.PreferredLanguage = model.PreferredLanguage;

        if (model.ProfileImage != null && model.ProfileImage.Length > 0)
        {
            var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", "profiles");
            if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);
            
            var uniqueFileName = Guid.NewGuid().ToString() + "_" + model.ProfileImage.FileName;
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);
            
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await model.ProfileImage.CopyToAsync(fileStream);
            }
            profile.ProfilePicture = "/uploads/profiles/" + uniqueFileName;
        }

        profile.UpdatedAt = DateTime.Now;

        // Also update IdentityUser phone if changed
        if (user.PhoneNumber != model.PhoneNumber)
        {
            user.PhoneNumber = model.PhoneNumber;
            await _userManager.UpdateAsync(user);
        }

        await _unitOfWork.CompleteAsync();
        TempData["SuccessMessage"] = "تم تحديث الملف الشخصي بنجاح!";
        
        return RedirectToAction(nameof(Index));
    }
}


