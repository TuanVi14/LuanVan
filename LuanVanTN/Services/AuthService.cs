using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using QuanLyTaiChinhCaNhan.Data;
using QuanLyTaiChinhCaNhan.Models.Entities;
using QuanLyTaiChinhCaNhan.Models.ViewModels;

namespace QuanLyTaiChinhCaNhan.Services;

public class AuthService
{
    private readonly QuanLyTaiChinhDbContext _dbContext;
    private readonly EmailService _emailService;

    public AuthService(QuanLyTaiChinhDbContext dbContext, EmailService emailService)
    {
        _dbContext = dbContext;
        _emailService = emailService;
    }

    public Task<bool> EmailExistsAsync(string email)
    {
        var normalizedEmail = NormalizeEmail(email);
        return _dbContext.Nguoidungs.AnyAsync(x => x.Email.ToLower() == normalizedEmail);
    }

    public async Task<Nguoidung> RegisterAsync(RegisterViewModel model)
    {
        var email = NormalizeEmail(model.Email);
        if (await EmailExistsAsync(email))
        {
            throw new InvalidOperationException("Email đã được sử dụng.");
        }

        var user = new Nguoidung
        {
            Hoten = model.HoTen.Trim(),
            Email = email,
            Matkhauhash = BCrypt.Net.BCrypt.HashPassword(model.Password),
            Vaitro = AppConstants.NguoiDung.VaiTroUser,
            Trangthai = AppConstants.NguoiDung.TrangThaiActive,
            Ngaytao = DateTime.Now,
            Ngaycapnhat = DateTime.Now
        };

        _dbContext.Nguoidungs.Add(user);
        await _dbContext.SaveChangesAsync();

        await EnsureDefaultConfigAsync(user.Nguoidungid);
        return user;
    }

    public async Task<Nguoidung?> LoginAsync(LoginViewModel model)
    {
        var email = NormalizeEmail(model.Email);
        var user = await _dbContext.Nguoidungs
            .Include(x => x.Cauhinhnguoidung)
            .FirstOrDefaultAsync(x => x.Email.ToLower() == email);

        if (user == null || user.Trangthai is AppConstants.NguoiDung.TrangThaiLocked or AppConstants.NguoiDung.TrangThaiDeleted)
        {
            return null;
        }

        if (user.Trangthai != AppConstants.NguoiDung.TrangThaiActive ||
            string.IsNullOrWhiteSpace(user.Matkhauhash) ||
            !BCrypt.Net.BCrypt.Verify(model.Password, user.Matkhauhash))
        {
            return null;
        }

        return user;
    }

    public async Task<Phiendangnhap> CreateSessionAsync(int userId, string? ipAddress, string? userAgent, bool rememberMe)
    {
        var session = new Phiendangnhap
        {
            Nguoidungid = userId,
            Refreshtoken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(48)),
            Diachiip = Truncate(ipAddress, 50),
            Trinhduyet = Truncate(userAgent, 100),
            Ngaytao = DateTime.Now,
            Ngayhethan = DateTime.Now.AddDays(rememberMe ? 30 : 1),
            Ngayhoatdongcuoi = DateTime.Now,
            Trangthai = true
        };

        _dbContext.Phiendangnhaps.Add(session);
        await _dbContext.SaveChangesAsync();
        return session;
    }

    public async Task LogoutAsync(int userId, int? sessionId = null)
    {
        var query = _dbContext.Phiendangnhaps.Where(x => x.Nguoidungid == userId && x.Trangthai);
        if (sessionId.HasValue)
        {
            query = query.Where(x => x.Phienid == sessionId.Value);
        }

        var activeSessions = await query.ToListAsync();
        foreach (var session in activeSessions)
        {
            session.Trangthai = false;
            session.Ngayhoatdongcuoi = DateTime.Now;
        }

        await _dbContext.SaveChangesAsync();
    }

    public async Task<ProfileViewModel?> GetProfileAsync(int userId)
    {
        var user = await _dbContext.Nguoidungs.AsNoTracking().FirstOrDefaultAsync(x => x.Nguoidungid == userId);
        if (user == null)
        {
            return null;
        }

        return new ProfileViewModel
        {
            HoTen = user.Hoten,
            Email = user.Email,
            AnhDaiDien = user.Anhdaidien,
            NgaySinh = user.Ngaysinh,
            GioiTinh = user.Gioitinh
        };
    }

    public async Task<bool> UpdateProfileAsync(int userId, ProfileViewModel model)
    {
        var user = await _dbContext.Nguoidungs.FirstOrDefaultAsync(x => x.Nguoidungid == userId);
        if (user == null)
        {
            return false;
        }

        user.Hoten = model.HoTen.Trim();
        user.Anhdaidien = string.IsNullOrWhiteSpace(model.AnhDaiDien) ? null : model.AnhDaiDien.Trim();
        user.Ngaysinh = model.NgaySinh;
        user.Gioitinh = string.IsNullOrWhiteSpace(model.GioiTinh) ? null : model.GioiTinh.Trim();
        user.Ngaycapnhat = DateTime.Now;
        await _dbContext.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ChangePasswordAsync(int userId, ChangePasswordViewModel model)
    {
        var user = await _dbContext.Nguoidungs.FirstOrDefaultAsync(x => x.Nguoidungid == userId);
        if (user == null || string.IsNullOrWhiteSpace(user.Matkhauhash) || !BCrypt.Net.BCrypt.Verify(model.CurrentPassword, user.Matkhauhash))
        {
            return false;
        }

        user.Matkhauhash = BCrypt.Net.BCrypt.HashPassword(model.NewPassword);
        user.Ngaycapnhat = DateTime.Now;
        await _dbContext.SaveChangesAsync();
        return true;
    }

    public Task<List<SessionViewModel>> GetSessionsAsync(int userId, int? currentSessionId)
    {
        return _dbContext.Phiendangnhaps
            .AsNoTracking()
            .Where(x => x.Nguoidungid == userId && x.Trangthai && x.Ngayhethan > DateTime.Now)
            .OrderByDescending(x => x.Ngayhoatdongcuoi)
            .Select(x => new SessionViewModel
            {
                PhienId = x.Phienid,
                ThietBi = x.Thietbi,
                TrinhDuyet = x.Trinhduyet,
                DiaChiIp = x.Diachiip,
                NgayTao = x.Ngaytao,
                NgayHetHan = x.Ngayhethan,
                NgayHoatDongCuoi = x.Ngayhoatdongcuoi,
                LaPhienHienTai = currentSessionId.HasValue && x.Phienid == currentSessionId.Value
            })
            .ToListAsync();
    }

    public async Task<bool> RevokeSessionAsync(int userId, int sessionId)
    {
        var session = await _dbContext.Phiendangnhaps.FirstOrDefaultAsync(x => x.Nguoidungid == userId && x.Phienid == sessionId && x.Trangthai);
        if (session == null)
        {
            return false;
        }

        session.Trangthai = false;
        session.Ngayhoatdongcuoi = DateTime.Now;
        await _dbContext.SaveChangesAsync();
        return true;
    }

    public bool IsTwoFactorEnabled(Nguoidung user)
    {
        var json = user.Cauhinhnguoidung?.Giatrimorong;
        if (string.IsNullOrWhiteSpace(json))
        {
            return false;
        }

        try
        {
            using var document = JsonDocument.Parse(json);
            var root = document.RootElement;
            return (root.TryGetProperty("Bat2FA", out var bat2Fa) && bat2Fa.ValueKind == JsonValueKind.True) ||
                   (root.TryGetProperty("BatXacThuc2FA", out var batXacThuc2Fa) && batXacThuc2Fa.ValueKind == JsonValueKind.True);
        }
        catch (JsonException)
        {
            return false;
        }
    }

    public async Task<string> CreateTwoFactorOtpAsync(Nguoidung user, string? ipAddress)
    {
        var otp = await CreateOtpAsync(user.Nguoidungid, AppConstants.MaXacThuc.XacThuc2FA, ipAddress, TimeSpan.FromMinutes(10));
        await _emailService.SendOtpAsync(user.Email, "Mã xác thực đăng nhập", otp);
        return otp;
    }

    public async Task<Nguoidung?> ValidateTwoFactorOtpAsync(string userToken, string otp)
    {
        if (!int.TryParse(userToken, out var userId))
        {
            return null;
        }

        var valid = await VerifyOtpAsync(userId, AppConstants.MaXacThuc.XacThuc2FA, otp, markAsUsed: true);
        if (!valid)
        {
            return null;
        }

        return await _dbContext.Nguoidungs.FirstOrDefaultAsync(x => x.Nguoidungid == userId && x.Trangthai == AppConstants.NguoiDung.TrangThaiActive);
    }

    public async Task RequestPasswordResetAsync(string email, string? ipAddress)
    {
        var normalizedEmail = NormalizeEmail(email);
        var user = await _dbContext.Nguoidungs.FirstOrDefaultAsync(x => x.Email.ToLower() == normalizedEmail && x.Trangthai == AppConstants.NguoiDung.TrangThaiActive);
        if (user == null)
        {
            return;
        }

        var otp = await CreateOtpAsync(user.Nguoidungid, AppConstants.MaXacThuc.QuenMatKhau, ipAddress, TimeSpan.FromMinutes(15));
        await _emailService.SendOtpAsync(user.Email, "Mã đặt lại mật khẩu", otp);
    }

    public async Task ResetPasswordAsync(ResetPasswordViewModel model)
    {
        var email = NormalizeEmail(model.Email);
        var user = await _dbContext.Nguoidungs.FirstOrDefaultAsync(x => x.Email.ToLower() == email && x.Trangthai == AppConstants.NguoiDung.TrangThaiActive);
        if (user == null)
        {
            throw new InvalidOperationException("Mã OTP không hợp lệ hoặc đã hết hạn.");
        }

        var valid = await VerifyOtpAsync(user.Nguoidungid, AppConstants.MaXacThuc.QuenMatKhau, model.Otp, markAsUsed: true);
        if (!valid)
        {
            throw new InvalidOperationException("Mã OTP không hợp lệ hoặc đã hết hạn.");
        }

        user.Matkhauhash = BCrypt.Net.BCrypt.HashPassword(model.Password);
        user.Ngaycapnhat = DateTime.Now;

        var activeSessions = await _dbContext.Phiendangnhaps.Where(x => x.Nguoidungid == user.Nguoidungid && x.Trangthai).ToListAsync();
        foreach (var session in activeSessions)
        {
            session.Trangthai = false;
            session.Ngayhoatdongcuoi = DateTime.Now;
        }

        await _dbContext.SaveChangesAsync();
    }

    public async Task<Nguoidung> GetOrCreateGoogleUserAsync(string email, string name, string googleId)
    {
        var normalizedEmail = NormalizeEmail(email);
        var user = await _dbContext.Nguoidungs.FirstOrDefaultAsync(x => x.Googleid == googleId || x.Email.ToLower() == normalizedEmail);
        if (user != null)
        {
            if (user.Trangthai is AppConstants.NguoiDung.TrangThaiLocked or AppConstants.NguoiDung.TrangThaiDeleted)
            {
                throw new InvalidOperationException("Tài khoản đã bị khóa hoặc đã xóa.");
            }

            if (string.IsNullOrWhiteSpace(user.Googleid))
            {
                user.Googleid = googleId;
                user.Ngaycapnhat = DateTime.Now;
                await _dbContext.SaveChangesAsync();
            }

            return user;
        }

        user = new Nguoidung
        {
            Hoten = string.IsNullOrWhiteSpace(name) ? normalizedEmail : name,
            Email = normalizedEmail,
            Googleid = googleId,
            Vaitro = AppConstants.NguoiDung.VaiTroUser,
            Trangthai = AppConstants.NguoiDung.TrangThaiActive,
            Ngaytao = DateTime.Now,
            Ngaycapnhat = DateTime.Now
        };

        _dbContext.Nguoidungs.Add(user);
        await _dbContext.SaveChangesAsync();
        await EnsureDefaultConfigAsync(user.Nguoidungid);
        return user;
    }

    private async Task EnsureDefaultConfigAsync(int userId)
    {
        var exists = await _dbContext.Cauhinhnguoidungs.AnyAsync(x => x.Nguoidungid == userId);
        if (exists)
        {
            return;
        }

        _dbContext.Cauhinhnguoidungs.Add(CreateDefaultConfig(userId));
        await _dbContext.SaveChangesAsync();
    }

    private async Task<string> CreateOtpAsync(int userId, string type, string? ipAddress, TimeSpan lifetime)
    {
        var oldCodes = await _dbContext.Maxacthucs
            .Where(x => x.Nguoidungid == userId && x.Loaima == type && !x.Dasudung)
            .ToListAsync();
        foreach (var code in oldCodes)
        {
            code.Dasudung = true;
        }

        var otp = RandomNumberGenerator.GetInt32(100000, 999999).ToString();
        _dbContext.Maxacthucs.Add(new Maxacthuc
        {
            Nguoidungid = userId,
            Loaima = type,
            Maotp = otp,
            Diachiip = Truncate(ipAddress, 50),
            Ngaytao = DateTime.Now,
            Ngayhethan = DateTime.Now.Add(lifetime),
            Dasudung = false,
            Solanthusai = 0
        });

        await _dbContext.SaveChangesAsync();
        return otp;
    }

    private async Task<bool> VerifyOtpAsync(int userId, string type, string otp, bool markAsUsed)
    {
        var code = await _dbContext.Maxacthucs
            .Where(x => x.Nguoidungid == userId && x.Loaima == type && !x.Dasudung)
            .OrderByDescending(x => x.Ngaytao)
            .FirstOrDefaultAsync();

        if (code == null || code.Ngayhethan < DateTime.Now || code.Solanthusai >= AppConstants.MaXacThuc.SoLanSaiToiDa)
        {
            return false;
        }

        if (!string.Equals(code.Maotp, otp.Trim(), StringComparison.Ordinal))
        {
            code.Solanthusai += 1;
            if (code.Solanthusai >= AppConstants.MaXacThuc.SoLanSaiToiDa)
            {
                code.Dasudung = true;
            }

            await _dbContext.SaveChangesAsync();
            return false;
        }

        if (markAsUsed)
        {
            code.Dasudung = true;
            await _dbContext.SaveChangesAsync();
        }

        return true;
    }

    private static Cauhinhnguoidung CreateDefaultConfig(int userId)
    {
        return new Cauhinhnguoidung
        {
            Nguoidungid = userId,
            Ngaybatdautuan = 2,
            Ngaybatdauthang = 1,
            Hienthisoduam = true,
            Tudongphanloai = true,
            Batthongbao = true,
            Batthongbaoai = true,
            Giatrimorong = "{}",
            Ngaytao = DateTime.Now,
            Ngaycapnhat = DateTime.Now
        };
    }

    private static string NormalizeEmail(string email)
    {
        return email.Trim().ToLowerInvariant();
    }

    private static string? Truncate(string? value, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return value;
        }

        return value.Length <= maxLength ? value : value[..maxLength];
    }
}
