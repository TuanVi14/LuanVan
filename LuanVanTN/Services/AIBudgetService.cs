using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using QuanLyTaiChinhCaNhan.Data;
using QuanLyTaiChinhCaNhan.Models.ViewModels;

namespace QuanLyTaiChinhCaNhan.Services;

public class AIBudgetService
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private readonly QuanLyTaiChinhDbContext _dbContext;
    private readonly NganSachService _nganSachService;
    private readonly GeminiService _geminiService;
    private readonly ILogger<AIBudgetService> _logger;

    public AIBudgetService(QuanLyTaiChinhDbContext dbContext, NganSachService nganSachService, GeminiService geminiService, ILogger<AIBudgetService> logger)
    {
        _dbContext = dbContext;
        _nganSachService = nganSachService;
        _geminiService = geminiService;
        _logger = logger;
    }

    public async Task<AIBudgetIndexViewModel> SuggestAsync(int userId, int months = 6)
    {
        months = Math.Clamp(months, 3, 6);
        var from = DateOnly.FromDateTime(DateTime.Today.AddMonths(-months));
        var monthly = await _dbContext.Giaodiches
            .Include(x => x.Danhmuc)
            .Where(x => x.Nguoidungid == userId && x.Loaigiaodich == AppConstants.GiaoDich.Chi && x.Ngaygiaodich >= from)
            .GroupBy(x => new { x.Danhmucid, x.Danhmuc.Tendanhmuc, x.Ngaygiaodich.Year, x.Ngaygiaodich.Month })
            .Select(x => new MonthlySpending
            {
                DanhMucId = x.Key.Danhmucid,
                TenDanhMuc = x.Key.Tendanhmuc,
                Nam = x.Key.Year,
                Thang = x.Key.Month,
                SoTien = x.Sum(t => t.Sotien)
            })
            .ToListAsync();

        if (monthly.Select(x => new { x.Nam, x.Thang }).Distinct().Count() < 2 || monthly.Count < 3)
        {
            return new AIBudgetIndexViewModel
            {
                DuDuLieu = false,
                TomTat = "Chưa đủ dữ liệu chi tiêu để sinh đề xuất ngân sách đáng tin cậy."
            };
        }

        var prompt = BuildPrompt(monthly);
        var geminiResult = await _geminiService.GenerateJsonAsync(prompt, 0.3);
        BudgetJson? budgetJson = null;
        if (geminiResult != null)
        {
            budgetJson = GeminiService.TryDeserialize<BudgetJson>(geminiResult.Text);
        }

        if (budgetJson?.deXuatNganSach == null || budgetJson.deXuatNganSach.Count == 0)
        {
            _logger.LogInformation("Using rule-based budget fallback for user {UserId}.", userId);
            budgetJson = BuildFallback(monthly);
        }

        var nextMonth = DateTime.Today.AddMonths(1);
        return new AIBudgetIndexViewModel
        {
            Suggestions = budgetJson.deXuatNganSach
                .Where(x => x.danhMucID > 0 && x.deXuatGioiHan > 0)
                .Select(x => new AIBudgetSuggestionViewModel
                {
                    Danhmucid = x.danhMucID,
                    Tendanhmuc = x.tenDanhMuc,
                    ChiTieuTrungBinh = x.chiTieuTrungBinh,
                    DeXuatGioiHan = x.deXuatGioiHan,
                    LyDo = x.lyDo,
                    ApDung = true
                })
                .OrderByDescending(x => x.DeXuatGioiHan)
                .ToList(),
            TomTat = budgetJson.tomTat,
            QuyTacApDung = budgetJson.quyTacApDung,
            DuDuLieu = true,
            Thang = (short)nextMonth.Month,
            Nam = (short)nextMonth.Year
        };
    }

    public async Task ApplyBudgetSuggestionsAsync(int userId, AIBudgetIndexViewModel model)
    {
        foreach (var suggestion in model.Suggestions.Where(x => x.ApDung && x.DeXuatGioiHan > 0))
        {
            await _nganSachService.UpsertAsync(userId, new NganSachFormViewModel
            {
                Danhmucid = suggestion.Danhmucid,
                Sotiengioihan = suggestion.DeXuatGioiHan,
                Thang = model.Thang,
                Nam = model.Nam,
                Ghichu = $"AI đề xuất: {suggestion.LyDo}"
            });
        }
    }

    private static string BuildPrompt(IReadOnlyList<MonthlySpending> monthly)
    {
        return $$"""
        Vai trò: Bạn là trợ lý lập ngân sách cá nhân.
        Lịch sử chi tiêu theo danh mục/tháng JSON: {{JsonSerializer.Serialize(monthly, JsonOptions)}}
        Hãy đề xuất ngân sách tháng tới. Chỉ trả về JSON hợp lệ theo schema:
        {
          "tomTat": "string",
          "quyTacApDung": "string",
          "deXuatNganSach": [
            {"danhMucID": 1, "tenDanhMuc": "string", "chiTieuTrungBinh": 100000, "deXuatGioiHan": 110000, "lyDo": "string"}
          ]
        }
        """;
    }

    private static BudgetJson BuildFallback(IReadOnlyList<MonthlySpending> monthly)
    {
        var categoryGroups = monthly.GroupBy(x => new { x.DanhMucId, x.TenDanhMuc });
        return new BudgetJson
        {
            tomTat = "Đề xuất rule-based dựa trên trung bình chi tiêu 3-6 tháng gần nhất.",
            quyTacApDung = "Giới hạn = trung bình tháng theo danh mục + biên an toàn 10%, làm tròn đến nghìn đồng.",
            deXuatNganSach = categoryGroups.Select(group =>
            {
                var average = group.Average(x => x.SoTien);
                return new BudgetSuggestionJson
                {
                    danhMucID = group.Key.DanhMucId,
                    tenDanhMuc = group.Key.TenDanhMuc,
                    chiTieuTrungBinh = Math.Round(average, 0),
                    deXuatGioiHan = Math.Round(average * 1.1m / 1000, 0) * 1000,
                    lyDo = "Trung bình lịch sử cộng biên an toàn 10%."
                };
            }).ToList()
        };
    }

    private sealed class MonthlySpending
    {
        public int DanhMucId { get; set; }
        public string TenDanhMuc { get; set; } = string.Empty;
        public int Nam { get; set; }
        public int Thang { get; set; }
        public decimal SoTien { get; set; }
    }

    private sealed class BudgetJson
    {
        public string tomTat { get; set; } = string.Empty;
        public string quyTacApDung { get; set; } = string.Empty;
        public List<BudgetSuggestionJson> deXuatNganSach { get; set; } = [];
    }

    private sealed class BudgetSuggestionJson
    {
        public int danhMucID { get; set; }
        public string tenDanhMuc { get; set; } = string.Empty;
        public decimal chiTieuTrungBinh { get; set; }
        public decimal deXuatGioiHan { get; set; }
        public string lyDo { get; set; } = string.Empty;
    }
}
