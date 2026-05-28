using Microsoft.EntityFrameworkCore;
using QuanLyTaiChinhCaNhan;
using QuanLyTaiChinhCaNhan.Data;
using QuanLyTaiChinhCaNhan.Models.Entities;
using QuanLyTaiChinhCaNhan.Models.ViewModels;

namespace QuanLyTaiChinhCaNhan.Services;

public class NoVayMuonService
{
    private readonly QuanLyTaiChinhDbContext _dbContext;

    public NoVayMuonService(QuanLyTaiChinhDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<NoVaymuon>> GetByUserAsync(int userId)
    {
        return _dbContext.NoVaymuons
            .Where(x => x.Nguoidungid == userId)
            .OrderBy(x => x.Trangthai)
            .ThenBy(x => x.Ngaydaohan)
            .ToListAsync();
    }

    public Task<NoVaymuon?> GetAsync(int id, int userId)
    {
        return _dbContext.NoVaymuons.Include(x => x.Lichsutranos).FirstOrDefaultAsync(x => x.Noid == id && x.Nguoidungid == userId);
    }

    public async Task<NoVaymuon> CreateAsync(int userId, NoVayMuonFormViewModel model)
    {
        ValidateDebtValues(model.Loaino, model.Trangthai);

        var debt = new NoVaymuon
        {
            Nguoidungid = userId,
            Loaino = model.Loaino,
            Tendoitac = model.Tendoitac.Trim(),
            Sodienthoai = model.Sodienthoai,
            Sotiengoc = model.Sotiengoc,
            Laisuat = model.Laisuat,
            Ngayvay = model.Ngayvay,
            Ngaydaohan = model.Ngaydaohan,
            Sotiendatra = model.Sotiendatra,
            Mota = model.Mota,
            Trangthai = model.Trangthai,
            Ngaytao = DateTime.Now,
            Ngaycapnhat = DateTime.Now
        };

        _dbContext.NoVaymuons.Add(debt);
        await _dbContext.SaveChangesAsync();
        return debt;
    }

    public async Task<bool> UpdateAsync(int userId, NoVayMuonFormViewModel model)
    {
        ValidateDebtValues(model.Loaino, model.Trangthai);

        if (model.Noid is null)
        {
            return false;
        }

        var debt = await GetAsync(model.Noid.Value, userId);
        if (debt == null)
        {
            return false;
        }

        debt.Loaino = model.Loaino;
        debt.Tendoitac = model.Tendoitac.Trim();
        debt.Sodienthoai = model.Sodienthoai;
        debt.Sotiengoc = model.Sotiengoc;
        debt.Laisuat = model.Laisuat;
        debt.Ngayvay = model.Ngayvay;
        debt.Ngaydaohan = model.Ngaydaohan;
        debt.Mota = model.Mota;
        debt.Trangthai = model.Trangthai;
        debt.Ngaycapnhat = DateTime.Now;
        await _dbContext.SaveChangesAsync();
        return true;
    }

    private static void ValidateDebtValues(string type, string status)
    {
        if (!AppConstants.NoVayMuon.AllTypes.Contains(type))
        {
            throw new ArgumentOutOfRangeException(nameof(type), type, "No_VayMuon.LoaiNo khong khop CHECK constraint.");
        }

        if (!AppConstants.NoVayMuon.AllStatuses.Contains(status))
        {
            throw new ArgumentOutOfRangeException(nameof(status), status, "No_VayMuon.TrangThai khong khop CHECK constraint.");
        }
    }

    public async Task AddPaymentAsync(int userId, TraNoFormViewModel model)
    {
        var debt = await GetAsync(model.Noid, userId) ?? throw new InvalidOperationException("Không tìm thấy khoản nợ/vay.");

        _dbContext.Lichsutranos.Add(new Lichsutrano
        {
            Noid = debt.Noid,
            Nguoidungid = userId,
            Sotientra = model.Sotientra,
            Ngaytra = model.Ngaytra,
            Ghichu = model.Ghichu,
            Ngaytao = DateTime.Now
        });

        await _dbContext.SaveChangesAsync();
    }

    public async Task<bool> DeleteAsync(int id, int userId)
    {
        var debt = await GetAsync(id, userId);
        if (debt == null)
        {
            return false;
        }

        _dbContext.NoVaymuons.Remove(debt);
        await _dbContext.SaveChangesAsync();
        return true;
    }
}
