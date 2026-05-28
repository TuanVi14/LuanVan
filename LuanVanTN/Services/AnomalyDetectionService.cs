using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using QuanLyTaiChinhCaNhan.Data;
using QuanLyTaiChinhCaNhan.Models.Entities;
using QuanLyTaiChinhCaNhan.Models.ViewModels;

namespace QuanLyTaiChinhCaNhan.Services;

public class AnomalyDetectionService
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private readonly QuanLyTaiChinhDbContext _dbContext;
    private readonly ThongBaoService _thongBaoService;
    private readonly GeminiService _geminiService;
    private readonly ILogger<AnomalyDetectionService> _logger;

    public AnomalyDetectionService(QuanLyTaiChinhDbContext dbContext, ThongBaoService thongBaoService, GeminiService geminiService, ILogger<AnomalyDetectionService> logger)
    {
        _dbContext = dbContext;
        _thongBaoService = thongBaoService;
        _geminiService = geminiService;
        _logger = logger;
    }

    public async Task<List<AnomalyAlertViewModel>> DetectAsync(int userId)
    {
        var recent = await _dbContext.Giaodiches
            .Include(x => x.Danhmuc)
            .Where(x => x.Nguoidungid == userId)
            .OrderByDescending(x => x.Ngaygiaodich)
            .ThenByDescending(x => x.Giogiaodich)
            .Take(50)
            .ToListAsync();

        var alerts = new List<AnomalyAlertViewModel>();
        foreach (var transaction in recent)
        {
            var alert = await AnalyzeTransactionAsync(userId, transaction.Giaodichid, createNotification: false);
            if (alert != null)
            {
                alerts.Add(alert);
            }
        }

        return alerts
            .GroupBy(x => x.Giaodichid)
            .Select(x => x.OrderByDescending(a => a.DiemRuiRo).First())
            .ToList();
    }

    public async Task<AnomalyAlertViewModel?> AnalyzeTransactionAsync(int userId, long transactionId, bool createNotification = true)
    {
        var transaction = await _dbContext.Giaodiches
            .Include(x => x.Danhmuc)
            .FirstOrDefaultAsync(x => x.Giaodichid == transactionId && x.Nguoidungid == userId);
        if (transaction == null)
        {
            return null;
        }

        var rules = await EvaluateRulesAsync(userId, transaction);
        if (rules.Count == 0)
        {
            return null;
        }

        var analysis = await AnalyzeWithGeminiAsync(transaction, rules) ?? BuildFallbackAnalysis(rules);
        if (!analysis.laBatThuong)
        {
            return null;
        }

        var alert = new AnomalyAlertViewModel
        {
            Giaodichid = transaction.Giaodichid,
            Ngaygiaodich = transaction.Ngaygiaodich,
            Mota = transaction.Mota ?? transaction.Danhmuc.Tendanhmuc,
            Sotien = transaction.Sotien,
            LyDo = analysis.lyDo,
            MucDo = analysis.diemRuiRo >= 8 ? "Cao" : analysis.diemRuiRo >= 5 ? "Vừa" : "Thấp",
            DiemRuiRo = analysis.diemRuiRo
        };

        if (createNotification)
        {
            await _thongBaoService.CreateAsync(
                userId,
                "Phát hiện giao dịch bất thường",
                alert.LyDo,
                AppConstants.ThongBao.CanhBaoAI,
                "GiaoDich",
                (int)transaction.Giaodichid,
                $"/GiaoDich/Details/{transaction.Giaodichid}");
        }

        return alert;
    }

    private async Task<List<string>> EvaluateRulesAsync(int userId, Giaodich transaction)
    {
        var rules = new List<string>();
        var history = await _dbContext.Giaodiches
            .Where(x => x.Nguoidungid == userId &&
                        x.Danhmucid == transaction.Danhmucid &&
                        x.Giaodichid != transaction.Giaodichid &&
                        x.Loaigiaodich == transaction.Loaigiaodich)
            .ToListAsync();

        if (history.Count >= 5 && transaction.Sotien > history.Average(x => x.Sotien) * 3)
        {
            rules.Add("Số tiền lớn hơn 3 lần trung bình cùng danh mục.");
        }

        if (transaction.Giogiaodich.HasValue &&
            (transaction.Giogiaodich.Value.Hour >= 23 || transaction.Giogiaodich.Value.Hour <= 5) &&
            transaction.Sotien >= 500_000)
        {
            rules.Add("Giao dịch từ 23h đến 5h và số tiền từ 500.000 VND.");
        }

        if (history.Count == 0 && transaction.Sotien >= 2_000_000)
        {
            rules.Add("Danh mục mới với số tiền từ 2.000.000 VND.");
        }

        return rules;
    }

    private async Task<AnomalyJson?> AnalyzeWithGeminiAsync(Giaodich transaction, IReadOnlyList<string> rules)
    {
        if (!_geminiService.IsConfigured)
        {
            return null;
        }

        var prompt = $$"""
        Vai trò: Bạn phân tích giao dịch cá nhân bất thường. Chỉ xác nhận nếu rủi ro có lý do rõ.
        Giao dịch JSON: {{JsonSerializer.Serialize(new { transaction.Giaodichid, transaction.Loaigiaodich, transaction.Sotien, transaction.Ngaygiaodich, transaction.Giogiaodich, transaction.Mota, DanhMuc = transaction.Danhmuc.Tendanhmuc }, JsonOptions)}}
        Rule C# đã vượt: {{JsonSerializer.Serialize(rules, JsonOptions)}}
        Chỉ trả về JSON:
        {"laBatThuong": true, "lyDo": "string", "diemRuiRo": 1}
        """;

        var result = await _geminiService.GenerateJsonAsync(prompt, 0.1);
        return result == null ? null : GeminiService.TryDeserialize<AnomalyJson>(result.Text);
    }

    private static AnomalyJson BuildFallbackAnalysis(IReadOnlyList<string> rules)
    {
        return new AnomalyJson
        {
            laBatThuong = true,
            lyDo = string.Join(" ", rules),
            diemRuiRo = rules.Count >= 2 ? 8 : 6
        };
    }

    private sealed class AnomalyJson
    {
        public bool laBatThuong { get; set; }
        public string lyDo { get; set; } = string.Empty;
        public int diemRuiRo { get; set; } = 5;
    }
}
