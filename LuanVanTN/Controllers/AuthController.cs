using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuanLyTaiChinhCaNhan.Models.Entities;
using QuanLyTaiChinhCaNhan.Models.ViewModels;
using QuanLyTaiChinhCaNhan.Services;

namespace QuanLyTaiChinhCaNhan.Controllers;

[AllowAnonymous]
public class AuthController : Controller
{
    private readonly AuthService _authService;
    private readonly IConfiguration _configuration;

    public AuthController(AuthService authService, IConfiguration configuration)
    {
        _authService = authService;
        _configuration = configuration;
    }

    [HttpGet]
    public IActionResult Login()
    {
        return View(new LoginViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = await _authService.LoginAsync(model);
        if (user == null)
        {
            ModelState.AddModelError(string.Empty, "Email hoặc mật khẩu không đúng, hoặc tài khoản đã bị khóa.");
            return View(model);
        }

        if (_authService.IsTwoFactorEnabled(user))
        {
            await _authService.CreateTwoFactorOtpAsync(user, HttpContext.Connection.RemoteIpAddress?.ToString());
            return RedirectToAction(nameof(TwoFactor), new { userToken = user.Nguoidungid.ToString(), rememberMe = model.RememberMe });
        }

        await SignInUserAsync(user, model.RememberMe);
        return RedirectToAction("Index", "Dashboard");
    }

    [HttpGet]
    public IActionResult TwoFactor(string userToken, bool rememberMe = false)
    {
        return View(new TwoFactorViewModel { UserToken = userToken, RememberMe = rememberMe });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> TwoFactor(TwoFactorViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = await _authService.ValidateTwoFactorOtpAsync(model.UserToken, model.Otp);
        if (user == null)
        {
            ModelState.AddModelError(string.Empty, "Mã OTP không hợp lệ hoặc đã hết hạn.");
            return View(model);
        }

        await SignInUserAsync(user, model.RememberMe);
        return RedirectToAction("Index", "Dashboard");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult GoogleLogin()
    {
        if (!IsGoogleConfigured())
        {
            TempData["Warning"] = "Google OAuth chưa được cấu hình.";
            return RedirectToAction(nameof(Login));
        }

        var properties = new AuthenticationProperties
        {
            RedirectUri = Url.Action(nameof(GoogleCallback))
        };
        return Challenge(properties, GoogleDefaults.AuthenticationScheme);
    }

    [HttpGet]
    public async Task<IActionResult> GoogleCallback()
    {
        if (!IsGoogleConfigured())
        {
            TempData["Warning"] = "Google OAuth chưa được cấu hình.";
            return RedirectToAction(nameof(Login));
        }

        var result = await HttpContext.AuthenticateAsync(GoogleDefaults.AuthenticationScheme);
        if (!result.Succeeded || result.Principal == null)
        {
            TempData["Warning"] = "Không thể đăng nhập bằng Google.";
            return RedirectToAction(nameof(Login));
        }

        var email = result.Principal.FindFirstValue(ClaimTypes.Email);
        var name = result.Principal.FindFirstValue(ClaimTypes.Name) ?? email ?? "Google User";
        var googleId = result.Principal.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(googleId))
        {
            TempData["Warning"] = "Google không trả về đủ thông tin tài khoản.";
            return RedirectToAction(nameof(Login));
        }

        try
        {
            var user = await _authService.GetOrCreateGoogleUserAsync(email, name, googleId);
            await SignInUserAsync(user, rememberMe: true);
            return RedirectToAction("Index", "Dashboard");
        }
        catch (InvalidOperationException ex)
        {
            TempData["Warning"] = ex.Message;
            return RedirectToAction(nameof(Login));
        }
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View(new RegisterViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            await _authService.RegisterAsync(model);
            TempData["Success"] = "Đăng ký thành công. Vui lòng đăng nhập.";
            return RedirectToAction(nameof(Login));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        var claimValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var sessionValue = User.FindFirstValue("SessionId");
        if (int.TryParse(claimValue, out var userId))
        {
            await _authService.LogoutAsync(userId, int.TryParse(sessionValue, out var sessionId) ? sessionId : null);
        }

        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    public IActionResult ForgotPassword()
    {
        return View(new ForgotPasswordViewModel());
    }

    [HttpGet]
    public IActionResult AccessDenied()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        await _authService.RequestPasswordResetAsync(model.Email, HttpContext.Connection.RemoteIpAddress?.ToString());
        ViewBag.Message = "Nếu email tồn tại, hệ thống đã gửi mã OTP đặt lại mật khẩu.";
        return View(model);
    }

    [HttpGet]
    public IActionResult ResetPassword(string token = "", string email = "")
    {
        return View(new ResetPasswordViewModel { Token = token, Email = email });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            await _authService.ResetPasswordAsync(model);
            TempData["Success"] = "Đã đặt lại mật khẩu. Vui lòng đăng nhập lại.";
            return RedirectToAction(nameof(Login));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }

    private async Task SignInUserAsync(Nguoidung user, bool rememberMe)
    {
        var session = await _authService.CreateSessionAsync(user.Nguoidungid, HttpContext.Connection.RemoteIpAddress?.ToString(), Request.Headers.UserAgent.ToString(), rememberMe);
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Nguoidungid.ToString()),
            new(ClaimTypes.Name, user.Hoten),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Role, user.Vaitro),
            new("SessionId", session.Phienid.ToString())
        };
        if (!string.IsNullOrWhiteSpace(user.Anhdaidien))
        {
            claims.Add(new("AnhDaiDien", user.Anhdaidien));
        }

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme)),
            new AuthenticationProperties
            {
                IsPersistent = rememberMe,
                ExpiresUtc = session.Ngayhethan
            });
    }

    private bool IsGoogleConfigured()
    {
        return !string.IsNullOrWhiteSpace(_configuration["Authentication:Google:ClientId"]) &&
               !string.IsNullOrWhiteSpace(_configuration["Authentication:Google:ClientSecret"]);
    }
}
