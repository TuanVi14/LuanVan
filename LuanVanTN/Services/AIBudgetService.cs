using Microsoft.EntityFrameworkCore;
using QuanLyTaiChinhCaNhan.Data;
using QuanLyTaiChinhCaNhan.Models.ViewModels;

namespace QuanLyTaiChinhCaNhan.Services;

public class AIBudgetService
{
    private readonly QuanLyTaiChinhDbContext _dbContext;
    private readonly NganSachService _nganSachService;

    public AIBudgetService(QuanLyTaiChinhDbContext dbContext, NganSachService nganSachService)
    {
        _dbContext = dbContext;
        _nganSachService = nganSachService;
    }

    public async Task<List<AIBudgetSuggestionViewModel>> SuggestAsync(int userId, int months = 6)
    {
        var from = DateOnly.FromDateTime(DateTime.Today.AddMonths(-months));
        var spending = await _dbContext.Giaodiches
            .Include(x => x.Danhmuc)
            .Where(x => x.Nguoidungid == userId && x.Loaigiaodich == "Chi" && x.Ngaygiaodich >= from)
            .GroupBy(x => new { x.Danhmucid, x.Danhmuc.Tendanhmuc })
            .Select(x => new AIBudgetSuggestionViewModel
            {
                Danhmucid = x.Key.Danhmucid,
                Tendanhmuc = x.Key.Tendanhmuc,
                ChiTieuTrungBinh = Math.Round(x.Sum(t => t.Sotien) / months, 0),
                DeXuatGioiHan = Math.Round(x.Sum(t => t.Sotien) / months * 1.1m, 0),
                LyDo = "Fallback rule-based: trung bình chi tiêu 3-6 tháng cộng biên an toàn 10%."
            })
            .OrderByDescending(x => x.DeXuatGioiHan)
            .ToListAsync();

        return spending;
    }

    public async Task ApplySuggestionsAsync(int userId)
    {
        var suggestions = await SuggestAsync(userId);
        var nextMonth = DateTime.Today.AddMonths(1);

        foreach (var suggestion in suggestions)
        {
            await _nganSachService.UpsertAsync(userId, new NganSachFormViewModel
            {
                Danhmucid = suggestion.Danhmucid,
                Sotiengioihan = suggestion.DeXuatGioiHan,
                Thang = (short)nextMonth.Month,
                Nam = (short)nextMonth.Year,
                Ghichu = suggestion.LyDo
            });
        }
    }
}
