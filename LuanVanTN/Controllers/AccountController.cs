using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using QuanLyTaiChinhCaNhan.Models.ViewModels;
using QuanLyTaiChinhCaNhan.Services;

namespace QuanLyTaiChinhCaNhan.Controllers;

public class AccountController : AppControllerBase
{
    private readonly AuthService _authService;

    public AccountController(AuthService authService)
    {
        _authService = authService;
    }

    [HttpGet]
    public async Task<IActionResult> Profile()
    {
        var profile = await _authService.GetProfileAsync(GetCurrentUserId());
        return profile == null ? NotFound() : View(profile);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Profile(ProfileViewModel model)
    {
        ModelState.Remove(nameof(ProfileViewModel.Email));
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        if (!await _authService.UpdateProfileAsync(GetCurrentUserId(), model))
        {
            return NotFound();
        }

        TempData["Success"] = "Da cap nhat ho so.";
        return RedirectToAction(nameof(Profile));
    }

    [HttpGet]
    public IActionResult ChangePassword()
    {
        return View(new ChangePasswordViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        if (!await _authService.ChangePasswordAsync(GetCurrentUserId(), model))
        {
            ModelState.AddModelError(string.Empty, "Mat khau hien tai khong dung.");
            return View(model);
        }

        TempData["Success"] = "Da doi mat khau.";
        return RedirectToAction(nameof(Profile));
    }

    [HttpGet]
    public async Task<IActionResult> Sessions()
    {
        return View(await _authService.GetSessionsAsync(GetCurrentUserId(), GetCurrentSessionId()));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RevokeSession(int id)
    {
        var isCurrent = GetCurrentSessionId() == id;
        if (!await _authService.RevokeSessionAsync(GetCurrentUserId(), id))
        {
            return NotFound();
        }

        if (isCurrent)
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Auth");
        }

        TempData["Success"] = "Da dang xuat thiet bi.";
        return RedirectToAction(nameof(Sessions));
    }

    private int? GetCurrentSessionId()
    {
        var sessionValue = User.FindFirstValue("SessionId");
        return int.TryParse(sessionValue, out var sessionId) ? sessionId : null;
    }
}
