using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using QuanLyTaiChinhCaNhan.Data;
using QuanLyTaiChinhCaNhan.Models.Entities;
using QuanLyTaiChinhCaNhan.Models.ViewModels;

namespace QuanLyTaiChinhCaNhan.Services;

public class AIAdvisorService
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private const string Disclaimer = "Nội dung chỉ mang tính tham khảo, không phải tư vấn tài chính chính thức. Hệ thống không tự động đặt lệnh, chuyển tiền hoặc ra quyết định thay người dùng.";
    private readonly QuanLyTaiChinhDbContext _dbContext;
    private readonly GeminiService _geminiService;
    private readonly ILogger<AIAdvisorService> _logger;

    public AIAdvisorService(QuanLyTaiChinhDbContext dbContext, GeminiService geminiService, ILogger<AIAdvisorService> logger)
    {
        _dbContext = dbContext;
        _geminiService = geminiService;
        _logger = logger;
    }

    public async Task<AIAdvisorViewModel> GetCurrentAsync(int userId)
    {
        return new AIAdvisorViewModel
        {
            KhuyenNghiHienTai = await _dbContext.Khuyennghiais
                .Where(x => x.Nguoidungid == userId &&
                            x.Loaikhuyennghi == AppConstants.KhuyenNghiAI.CoVanViMo &&
                            x.Trangthai == AppConstants.KhuyenNghiAI.TrangThaiActive &&
                            x.Ngayhethan > DateTime.Now)
                .OrderByDescending(x => x.Ngaytao)
                .FirstOrDefaultAsync(),
            TinMoiNhat = await _dbContext.VwTintucmoinhats
                .OrderByDescending(x => x.Ngayxuatban)
                .Take(5)
                .ToListAsync(),
            TomTatViMo = await _dbContext.VwTomtatvimo7ngays.ToListAsync(),
            Disclaimer = Disclaimer
        };
    }

    public async Task<Khuyennghiai> GenerateAsync(int userId)
    {
        var cached = await _dbContext.Khuyennghiais
            .Where(x => x.Nguoidungid == userId &&
                        x.Loaikhuyennghi == AppConstants.KhuyenNghiAI.CoVanViMo &&
                        x.Trangthai == AppConstants.KhuyenNghiAI.TrangThaiActive &&
                        x.Ngayhethan > DateTime.Now)
            .OrderByDescending(x => x.Ngaytao)
            .FirstOrDefaultAsync();
        if (cached != null)
        {
            cached.Solanxem += 1;
            await _dbContext.SaveChangesAsync();
            return cached;
        }

        var profile = await BuildFinancialProfileAsync(userId);
        var macroContext = await GetMacroContextAsync();
        var prompt = BuildPrompt(profile, macroContext);
        var geminiResult = await _geminiService.GenerateJsonAsync(prompt, 0.4);
        AdvisorJson? advisorJson = null;
        if (geminiResult != null)
        {
            advisorJson = GeminiService.TryDeserialize<AdvisorJson>(geminiResult.Text);
        }

        if (advisorJson == null)
        {
            _logger.LogInformation("Using rule-based macro advisor fallback for user {UserId}.", userId);
            advisorJson = BuildFallback(profile, macroContext);
        }

        var recommendation = new Khuyennghiai
        {
            Nguoidungid = userId,
            Loaikhuyennghi = AppConstants.KhuyenNghiAI.CoVanViMo,
            Promptgui = prompt,
            Tintucthamkhao = macroContext.ChunkIds.Count > 0 ? macroContext.ChunkIds : macroContext.NewsIds,
            Hososnapshot = JsonSerializer.Serialize(profile, JsonOptions),
            Kichbanjson = JsonSerializer.Serialize(new { advisorJson.disclaimer, advisorJson.kichBan, advisorJson.hanhDongKhongDuocTuDong }, JsonOptions),
            Diemruiro = (short)Math.Clamp(advisorJson.diemRuiRo, 1, 10),
            Nhietkett = NormalizeThermometer(advisorJson.nhietKeTT),
            Tomtatngan = Truncate(advisorJson.tomTatNgan, 500),
            Mohinhllm = geminiResult?.Model ?? "RuleBasedFallback",
            Sotokendung = geminiResult?.TokenCount,
            Thoigianxulyms = geminiResult == null ? null : (int)Math.Min(geminiResult.ElapsedMilliseconds, int.MaxValue),
            Trangthai = AppConstants.KhuyenNghiAI.TrangThaiActive,
            Ngaytao = DateTime.Now,
            Ngayhethan = DateTime.Now.AddHours(12)
        };

        _dbContext.Khuyennghiais.Add(recommendation);
        await _dbContext.SaveChangesAsync();
        return recommendation;
    }

    public async Task<bool> SaveFeedbackAsync(int userId, int recommendationId, short feedback, string? note)
    {
        if (feedback is not (-1 or 1))
        {
            throw new ArgumentOutOfRangeException(nameof(feedback), "Feedback phai la -1 hoac 1.");
        }

        var recommendation = await _dbContext.Khuyennghiais
            .FirstOrDefaultAsync(x => x.Khuyennghiid == recommendationId && x.Nguoidungid == userId);
        if (recommendation == null)
        {
            return false;
        }

        recommendation.Phanhoinguoidung = feedback;
        if (!string.IsNullOrWhiteSpace(note))
        {
            var trimmedNote = note.Trim();
            recommendation.Ghichuphanhoi = trimmedNote.Length <= 500 ? trimmedNote : trimmedNote[..500];
        }

        await _dbContext.SaveChangesAsync();
        return true;
    }

    private async Task<FinancialProfile> BuildFinancialProfileAsync(int userId)
    {
        var from = DateOnly.FromDateTime(DateTime.Today.AddMonths(-3));
        var transactions = await _dbContext.Giaodiches
            .Include(x => x.Danhmuc)
            .Where(x => x.Nguoidungid == userId && x.Ngaygiaodich >= from)
            .ToListAsync();
        var accounts = await _dbContext.Taikhoans.Where(x => x.Nguoidungid == userId && x.Trangthai).ToListAsync();
        var budgets = await _dbContext.Ngansaches.Include(x => x.Danhmuc).Where(x => x.Nguoidungid == userId).OrderByDescending(x => x.Nam).ThenByDescending(x => x.Thang).Take(12).ToListAsync();
        var debts = await _dbContext.NoVaymuons.Where(x => x.Nguoidungid == userId && x.Trangthai != AppConstants.NoVayMuon.DaTra).ToListAsync();

        return new FinancialProfile
        {
            TongThu3Thang = transactions.Where(x => x.Loaigiaodich == AppConstants.GiaoDich.Thu).Sum(x => x.Sotien),
            TongChi3Thang = transactions.Where(x => x.Loaigiaodich == AppConstants.GiaoDich.Chi).Sum(x => x.Sotien),
            TongSoDu = accounts.Sum(x => x.Sodu),
            TongNo = debts.Where(x => x.Loaino == AppConstants.NoVayMuon.ToiVay).Sum(x => Math.Max(0, x.Sotiengoc - x.Sotiendatra)),
            ChiTheoDanhMuc = transactions
                .Where(x => x.Loaigiaodich == AppConstants.GiaoDich.Chi)
                .GroupBy(x => x.Danhmuc.Tendanhmuc)
                .Select(x => new ChartPointViewModel { Label = x.Key, Value = x.Sum(t => t.Sotien) })
                .OrderByDescending(x => x.Value)
                .Take(8)
                .ToList(),
            NganSach = budgets.Select(x => new { x.Danhmuc.Tendanhmuc, x.Thang, x.Nam, x.Sotiengioihan, x.Sotiendachitieu }).ToList<object>()
        };
    }

    private async Task<MacroContext> GetMacroContextAsync()
    {
        var chunks = await _dbContext.TintucChunks
            .Include(x => x.Tintuc)
                .ThenInclude(x => x.Nguontin)
            .OrderByDescending(x => x.Tintuc.Ngayxuatban)
            .Take(8)
            .ToListAsync();
        if (chunks.Count > 0)
        {
            return new MacroContext
            {
                ChunkIds = chunks.Select(x => x.Chunkid).ToList(),
                Items = chunks.Select(x => new MacroItem(x.Tintuc.Tieude, x.Noidungchunk, x.Tintuc.Phanloai, x.Tintuc.Mucdotacdong, x.Tintuc.Nguontin.Dotincay, x.Tintuc.Ngayxuatban)).ToList()
            };
        }

        var news = await _dbContext.Tintucvimos
            .Include(x => x.Nguontin)
            .OrderByDescending(x => x.Nguontin.Dotincay)
            .ThenByDescending(x => x.Ngayxuatban)
            .Take(8)
            .ToListAsync();

        return new MacroContext
        {
            NewsIds = news.Select(x => x.Tintucid).ToList(),
            Items = news.Select(x => new MacroItem(x.Tieude, x.Tomtatai ?? x.Noidungday[..Math.Min(500, x.Noidungday.Length)], x.Phanloai, x.Mucdotacdong, x.Nguontin.Dotincay, x.Ngayxuatban)).ToList()
        };
    }

    private static string BuildPrompt(FinancialProfile profile, MacroContext macroContext)
    {
        return $$"""
        Vai trò: Bạn là cố vấn tài chính cá nhân hỗ trợ người dùng Việt Nam phân tích rủi ro vĩ mô.
        Dữ liệu cá nhân JSON: {{JsonSerializer.Serialize(profile, JsonOptions)}}
        Dữ liệu vĩ mô JSON: {{JsonSerializer.Serialize(macroContext.Items, JsonOptions)}}
        Ràng buộc pháp lý: {{Disclaimer}}
        Không được khuyến nghị đặt lệnh, chuyển tiền, vay tiền, mua/bán tài sản như quyết định bắt buộc.
        Chỉ trả về JSON hợp lệ theo schema:
        {
          "tomTatNgan": "string <= 500 ký tự",
          "nhietKeTT": "SoHai|ThanTrong|TrungTinh|LacQuan|ThamLam",
          "diemRuiRo": 1,
          "disclaimer": "string",
          "kichBan": [{"ten":"string","phanTich":"string","hanhDongThamKhao":["string"]}],
          "hanhDongKhongDuocTuDong": ["string"]
        }
        """;
    }

    private static AdvisorJson BuildFallback(FinancialProfile profile, MacroContext macroContext)
    {
        var spendingRatio = profile.TongThu3Thang <= 0 ? 1 : profile.TongChi3Thang / profile.TongThu3Thang;
        var risk = spendingRatio > 0.9m || profile.TongNo > profile.TongSoDu ? 8 : spendingRatio > 0.7m ? 6 : 4;
        return new AdvisorJson
        {
            tomTatNgan = risk >= 8
                ? "Dòng tiền đang chịu áp lực, nên tăng dự phòng tiền mặt và rà soát các khoản chi linh hoạt."
                : "Tình hình tài chính tương đối ổn định, nên duy trì ngân sách và theo dõi biến động vĩ mô.",
            nhietKeTT = risk >= 8 ? AppConstants.KhuyenNghiAI.NhietKeThanTrong : AppConstants.KhuyenNghiAI.NhietKeTrungTinh,
            diemRuiRo = risk,
            disclaimer = Disclaimer,
            kichBan =
            [
                new AdvisorScenario("Kịch bản thận trọng", "Ưu tiên thanh khoản và giảm chi không thiết yếu.", ["Giữ quỹ dự phòng", "Theo dõi ngân sách tuần"]),
                new AdvisorScenario("Kịch bản cơ sở", "Duy trì kế hoạch hiện tại, điều chỉnh nếu chi vượt ngân sách.", ["Xem lại nhóm chi cao nhất"])
            ],
            hanhDongKhongDuocTuDong = ["Không tự động chuyển tiền", "Không tự động đặt lệnh đầu tư"]
        };
    }

    private static string NormalizeThermometer(string? value)
    {
        return AppConstants.KhuyenNghiAI.AllThermometers.Contains(value)
            ? value!
            : AppConstants.KhuyenNghiAI.NhietKeTrungTinh;
    }

    private static string Truncate(string value, int maxLength) => value.Length <= maxLength ? value : value[..maxLength];

    private sealed class FinancialProfile
    {
        public decimal TongThu3Thang { get; set; }
        public decimal TongChi3Thang { get; set; }
        public decimal TongSoDu { get; set; }
        public decimal TongNo { get; set; }
        public IReadOnlyList<ChartPointViewModel> ChiTheoDanhMuc { get; set; } = [];
        public IReadOnlyList<object> NganSach { get; set; } = [];
    }

    private sealed class MacroContext
    {
        public List<int> ChunkIds { get; set; } = [];
        public List<int> NewsIds { get; set; } = [];
        public IReadOnlyList<MacroItem> Items { get; set; } = [];
    }

    private sealed record MacroItem(string TieuDe, string NoiDung, string PhanLoai, string? MucDoTacDong, short DoTinCay, DateTime NgayXuatBan);
    private sealed record AdvisorScenario(string ten, string phanTich, IReadOnlyList<string> hanhDongThamKhao);

    private sealed class AdvisorJson
    {
        public string tomTatNgan { get; set; } = string.Empty;
        public string nhietKeTT { get; set; } = AppConstants.KhuyenNghiAI.NhietKeTrungTinh;
        public int diemRuiRo { get; set; } = 5;
        public string disclaimer { get; set; } = Disclaimer;
        public IReadOnlyList<AdvisorScenario> kichBan { get; set; } = [];
        public IReadOnlyList<string> hanhDongKhongDuocTuDong { get; set; } = [];
    }
}
