using System.Globalization;
using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using QuanLyTaiChinhCaNhan.Data;
using QuanLyTaiChinhCaNhan.Models.Entities;
using QuanLyTaiChinhCaNhan.Models.ViewModels;

namespace QuanLyTaiChinhCaNhan.Services;

public class BaoCaoService
{
    private static readonly CultureInfo VietnameseCulture = CultureInfo.GetCultureInfo("vi-VN");
    private readonly QuanLyTaiChinhDbContext _dbContext;
    private readonly TaiKhoanService _taiKhoanService;
    private readonly ThongBaoService _thongBaoService;

    public BaoCaoService(QuanLyTaiChinhDbContext dbContext, TaiKhoanService taiKhoanService, ThongBaoService thongBaoService)
    {
        _dbContext = dbContext;
        _taiKhoanService = taiKhoanService;
        _thongBaoService = thongBaoService;
    }

    public async Task<DashboardViewModel> GetDashboardAsync(int userId, int? month = null, int? year = null)
    {
        var selectedMonth = Math.Clamp(month ?? DateTime.Today.Month, 1, 12);
        var selectedYear = Math.Clamp(year ?? DateTime.Today.Year, 2000, 2100);
        var start = new DateOnly(selectedYear, selectedMonth, 1);
        var end = start.AddMonths(1).AddDays(-1);

        var transactions = await _dbContext.Giaodiches
            .Include(x => x.Danhmuc)
            .Where(x => x.Nguoidungid == userId && x.Ngaygiaodich >= start && x.Ngaygiaodich <= end)
            .ToListAsync();

        var accounts = await _dbContext.Taikhoans
            .Where(x => x.Nguoidungid == userId && x.Trangthai)
            .OrderBy(x => x.Tentaikhoan)
            .ToListAsync();

        var debts = await _dbContext.NoVaymuons
            .Where(x => x.Nguoidungid == userId && x.Loaino == AppConstants.NoVayMuon.ToiVay && x.Trangthai != AppConstants.NoVayMuon.DaTra)
            .ToListAsync();

        var daily = transactions
            .GroupBy(x => x.Ngaygiaodich)
            .OrderBy(x => x.Key)
            .ToList();

        return new DashboardViewModel
        {
            Thang = selectedMonth,
            Nam = selectedYear,
            TongThu = transactions.Where(x => x.Loaigiaodich == AppConstants.GiaoDich.Thu).Sum(x => x.Sotien),
            TongChi = transactions.Where(x => x.Loaigiaodich == AppConstants.GiaoDich.Chi).Sum(x => x.Sotien),
            TongSoDu = await _taiKhoanService.GetTotalBalanceAsync(userId),
            TongTaiSan = accounts.Where(x => x.Tinhvaotongtai && x.Sodu > 0).Sum(x => x.Sodu),
            TongNo = debts.Sum(x => Math.Max(0, x.Sotiengoc - x.Sotiendatra)),
            ChartLabels = daily.Select(x => x.Key.ToString("dd/MM", VietnameseCulture)).ToList(),
            ThuTheoNgay = daily.Select(x => x.Where(t => t.Loaigiaodich == AppConstants.GiaoDich.Thu).Sum(t => t.Sotien)).ToList(),
            ChiTheoNgay = daily.Select(x => x.Where(t => t.Loaigiaodich == AppConstants.GiaoDich.Chi).Sum(t => t.Sotien)).ToList(),
            ThuChiTheoDanhMuc = transactions
                .Where(x => x.Loaigiaodich is AppConstants.GiaoDich.Thu or AppConstants.GiaoDich.Chi)
                .GroupBy(x => $"{x.Danhmuc.Tendanhmuc} ({x.Loaigiaodich})")
                .Select(x => new ChartPointViewModel { Label = x.Key, Value = x.Sum(t => t.Sotien) })
                .OrderByDescending(x => x.Value)
                .Take(10)
                .ToList(),
            CoCauChiTieu = transactions
                .Where(x => x.Loaigiaodich == AppConstants.GiaoDich.Chi)
                .GroupBy(x => x.Danhmuc.Tendanhmuc)
                .Select(x => new ChartPointViewModel { Label = x.Key, Value = x.Sum(t => t.Sotien) })
                .OrderByDescending(x => x.Value)
                .Take(10)
                .ToList(),
            SoDuTheoTaiKhoan = accounts
                .Select(x => new ChartPointViewModel { Label = x.Tentaikhoan, Value = x.Sodu })
                .ToList(),
            NganSachGanDay = await _dbContext.VwNgansaches.Where(x => x.Nguoidungid == userId).Take(5).ToListAsync(),
            ThongBaoMoi = await _thongBaoService.GetUnreadAsync(userId, 5)
        };
    }

    public async Task<BaoCaoResultViewModel> GetReportAsync(int userId, BaoCaoFilterViewModel filter)
    {
        filter.Page = Math.Max(1, filter.Page);
        filter.PageSize = Math.Clamp(filter.PageSize, 5, 100);

        var query = BuildReportQuery(userId, filter);
        var allItems = await ProjectReportQuery(query)
            .OrderByDescending(x => x.Ngaygiaodich)
            .ThenByDescending(x => x.Giaodichid)
            .ToListAsync();

        var pagedItems = allItems
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToList();

        return new BaoCaoResultViewModel
        {
            Filter = filter,
            AllItems = allItems,
            Items = new PagedResult<BaoCaoTransactionViewModel>(pagedItems, allItems.Count, filter.Page, filter.PageSize),
            TongThu = allItems.Where(x => x.Loaigiaodich == AppConstants.GiaoDich.Thu).Sum(x => x.Sotien),
            TongChi = allItems.Where(x => x.Loaigiaodich == AppConstants.GiaoDich.Chi).Sum(x => x.Sotien)
        };
    }

    public byte[] ExportExcel(BaoCaoResultViewModel report)
    {
        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Bao cao giao dich");
        worksheet.Cell(1, 1).Value = "Báo cáo giao dịch";
        worksheet.Range(1, 1, 1, 7).Merge().Style.Font.SetBold().Font.SetFontSize(16);
        worksheet.Cell(2, 1).Value = $"Từ ngày {report.Filter.TuNgay:dd/MM/yyyy} đến ngày {report.Filter.DenNgay:dd/MM/yyyy}";

        var headers = new[] { "Ngày", "Loại", "Tài khoản", "Danh mục", "Nội dung", "Số tiền", "Mã giao dịch" };
        for (var i = 0; i < headers.Length; i++)
        {
            worksheet.Cell(4, i + 1).Value = headers[i];
            worksheet.Cell(4, i + 1).Style.Font.SetBold();
            worksheet.Cell(4, i + 1).Style.Fill.SetBackgroundColor(XLColor.FromHtml("#D9EAF7"));
        }

        var row = 5;
        foreach (var item in report.AllItems)
        {
            worksheet.Cell(row, 1).Value = item.Ngaygiaodich.ToString("dd/MM/yyyy", VietnameseCulture);
            worksheet.Cell(row, 2).Value = item.Loaigiaodich;
            worksheet.Cell(row, 3).Value = item.Tentaikhoan;
            worksheet.Cell(row, 4).Value = item.Tendanhmuc;
            worksheet.Cell(row, 5).Value = item.Mota ?? string.Empty;
            worksheet.Cell(row, 6).Value = item.Sotien;
            worksheet.Cell(row, 6).Style.NumberFormat.Format = "#,##0 [$₫-vi-VN]";
            worksheet.Cell(row, 7).Value = item.Giaodichid;
            row++;
        }

        row++;
        worksheet.Cell(row, 5).Value = "Tổng thu";
        worksheet.Cell(row, 6).Value = report.TongThu;
        worksheet.Cell(row + 1, 5).Value = "Tổng chi";
        worksheet.Cell(row + 1, 6).Value = report.TongChi;
        worksheet.Cell(row + 2, 5).Value = "Chênh lệch";
        worksheet.Cell(row + 2, 6).Value = report.ChenhLech;
        worksheet.Range(row, 5, row + 2, 6).Style.Font.SetBold();
        worksheet.Range(row, 6, row + 2, 6).Style.NumberFormat.Format = "#,##0 [$₫-vi-VN]";
        worksheet.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    public byte[] ExportPdf(BaoCaoResultViewModel report)
    {
        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(24);
                page.DefaultTextStyle(x => x.FontSize(10).FontFamily("Arial"));
                page.Header().Column(column =>
                {
                    column.Item().Text("Báo cáo giao dịch").FontSize(18).Bold();
                    column.Item().Text($"Từ ngày {report.Filter.TuNgay:dd/MM/yyyy} đến ngày {report.Filter.DenNgay:dd/MM/yyyy}");
                });
                page.Content().PaddingVertical(12).Column(column =>
                {
                    column.Item().Row(row =>
                    {
                        row.RelativeItem().Text($"Tổng thu: {FormatVnd(report.TongThu)}").Bold();
                        row.RelativeItem().Text($"Tổng chi: {FormatVnd(report.TongChi)}").Bold();
                        row.RelativeItem().Text($"Chênh lệch: {FormatVnd(report.ChenhLech)}").Bold();
                    });
                    column.Item().PaddingTop(12).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(70);
                            columns.ConstantColumn(70);
                            columns.RelativeColumn();
                            columns.RelativeColumn();
                            columns.RelativeColumn(2);
                            columns.ConstantColumn(100);
                        });

                        string[] headers = ["Ngày", "Loại", "Tài khoản", "Danh mục", "Nội dung", "Số tiền"];
                        foreach (var header in headers)
                        {
                            table.Cell().Element(HeaderCell).Text(header);
                        }

                        foreach (var item in report.AllItems)
                        {
                            table.Cell().Element(BodyCell).Text(item.Ngaygiaodich.ToString("dd/MM/yyyy", VietnameseCulture));
                            table.Cell().Element(BodyCell).Text(item.Loaigiaodich);
                            table.Cell().Element(BodyCell).Text(item.Tentaikhoan);
                            table.Cell().Element(BodyCell).Text(item.Tendanhmuc);
                            table.Cell().Element(BodyCell).Text(item.Mota ?? "-");
                            table.Cell().Element(BodyCell).AlignRight().Text(FormatVnd(item.Sotien));
                        }
                    });
                });
                page.Footer().AlignCenter().Text(text =>
                {
                    text.Span("Trang ");
                    text.CurrentPageNumber();
                    text.Span(" / ");
                    text.TotalPages();
                });
            });
        }).GeneratePdf();
    }

    private IQueryable<Giaodich> BuildReportQuery(int userId, BaoCaoFilterViewModel filter)
    {
        var query = _dbContext.Giaodiches
            .Include(x => x.Taikhoan)
            .Include(x => x.Danhmuc)
            .Where(x => x.Nguoidungid == userId && x.Ngaygiaodich >= filter.TuNgay && x.Ngaygiaodich <= filter.DenNgay);

        if (!string.IsNullOrWhiteSpace(filter.LoaiGiaoDich))
        {
            query = query.Where(x => x.Loaigiaodich == filter.LoaiGiaoDich);
        }

        if (filter.TaiKhoanId.HasValue)
        {
            query = query.Where(x => x.Taikhoanid == filter.TaiKhoanId.Value || x.Taikhoannhanid == filter.TaiKhoanId.Value);
        }

        if (filter.DanhMucId.HasValue)
        {
            query = query.Where(x => x.Danhmucid == filter.DanhMucId.Value);
        }

        return query;
    }

    private static IQueryable<BaoCaoTransactionViewModel> ProjectReportQuery(IQueryable<Giaodich> query)
    {
        return query.Select(x => new BaoCaoTransactionViewModel
        {
            Giaodichid = x.Giaodichid,
            Ngaygiaodich = x.Ngaygiaodich,
            Loaigiaodich = x.Loaigiaodich,
            Tentaikhoan = x.Taikhoan.Tentaikhoan,
            Tendanhmuc = x.Danhmuc.Tendanhmuc,
            Mota = x.Mota,
            Sotien = x.Sotien
        });
    }

    private static string FormatVnd(decimal value)
    {
        return string.Format(VietnameseCulture, "{0:N0} ₫", value);
    }

    private static IContainer HeaderCell(IContainer container)
    {
        return container.Background(Colors.Grey.Lighten2).Border(1).BorderColor(Colors.Grey.Lighten1).Padding(4).DefaultTextStyle(x => x.Bold());
    }

    private static IContainer BodyCell(IContainer container)
    {
        return container.BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(4);
    }
}
