using Microsoft.EntityFrameworkCore;
using QuanLyTaiChinhCaNhan.Data;
using QuanLyTaiChinhCaNhan.Models.Entities;
using QuanLyTaiChinhCaNhan.Models.ViewModels;
using System.Security.Cryptography;

namespace QuanLyTaiChinhCaNhan.Services;

public class AuthService
{
    private readonly QuanLyTaiChinhDbContext _dbContext;

    public AuthService(QuanLyTaiChinhDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<bool> EmailExistsAsync(string email)
    {
        return _dbContext.Nguoidungs.AnyAsync(x => x.Email.ToLower() == email.ToLower());
    }

    public async Task<Nguoidung> RegisterAsync(RegisterViewModel model)
    {
        if (await EmailExistsAsync(model.Email))
        {
            throw new InvalidOperationException("Email đã được sử dụng.");
        }

        var user = new Nguoidung
        {
            Hoten = model.HoTen.Trim(),
            Email = model.Email.Trim().ToLower(),
            Matkhauhash = BCrypt.Net.BCrypt.HashPassword(model.Password),
            Vaitro = "User",
            Trangthai = "HoatDong",
            Ngaytao = DateTime.Now,
            Ngaycapnhat = DateTime.Now
        };

        _dbContext.Nguoidungs.Add(user);
        await _dbContext.SaveChangesAsync();
        return user;
    }

    public async Task<Nguoidung?> LoginAsync(LoginViewModel model)
    {
        var user = await _dbContext.Nguoidungs
            .FirstOrDefaultAsync(x => x.Email.ToLower() == model.Email.ToLower() && x.Trangthai != "Khoa");

        if (user?.Matkhauhash == null || !BCrypt.Net.BCrypt.Verify(model.Password, user.Matkhauhash))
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
            Diachiip = ipAddress,
            Trinhduyet = userAgent,
            Ngaytao = DateTime.Now,
            Ngayhethan = DateTime.Now.AddDays(rememberMe ? 30 : 1),
            Ngayhoatdongcuoi = DateTime.Now,
            Trangthai = true
        };

        _dbContext.Phiendangnhaps.Add(session);
        await _dbContext.SaveChangesAsync();
        return session;
    }

    public async Task LogoutAsync(int userId)
    {
        var activeSessions = await _dbContext.Phiendangnhaps
            .Where(x => x.Nguoidungid == userId && x.Trangthai)
            .ToListAsync();

        foreach (var session in activeSessions)
        {
            session.Trangthai = false;
            session.Ngayhoatdongcuoi = DateTime.Now;
        }

        await _dbContext.SaveChangesAsync();
    }
}
