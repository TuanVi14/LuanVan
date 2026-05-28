using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using QuanLyTaiChinhCaNhan;
using QuanLyTaiChinhCaNhan.Models.Entities;

namespace QuanLyTaiChinhCaNhan.Models.ViewModels;

public class DashboardViewModel
{
    public int Thang { get; set; } = DateTime.Today.Month;
    public int Nam { get; set; } = DateTime.Today.Year;
    public decimal TongThu { get; set; }
    public decimal TongChi { get; set; }
    public decimal ThangDu => TongThu - TongChi;
    public decimal TongSoDu { get; set; }
    public decimal TongTaiSan { get; set; }
    public decimal TongNo { get; set; }
    public IReadOnlyList<string> ChartLabels { get; set; } = [];
    public IReadOnlyList<decimal> ThuTheoNgay { get; set; } = [];
    public IReadOnlyList<decimal> ChiTheoNgay { get; set; } = [];
    public IReadOnlyList<ChartPointViewModel> ThuChiTheoDanhMuc { get; set; } = [];
    public IReadOnlyList<ChartPointViewModel> CoCauChiTieu { get; set; } = [];
    public IReadOnlyList<ChartPointViewModel> SoDuTheoTaiKhoan { get; set; } = [];
    public IReadOnlyList<VwNgansach> NganSachGanDay { get; set; } = [];
    public IReadOnlyList<Thongbao> ThongBaoMoi { get; set; } = [];
}

public class ChartPointViewModel
{
    public string Label { get; set; } = string.Empty;
    public decimal Value { get; set; }
}

public class TaiKhoanFormViewModel
{
    public int? Taikhoanid { get; set; }

    [Required, StringLength(100)]
    public string Tentaikhoan { get; set; } = string.Empty;

    [Required, StringLength(15)]
    public string Loaitaikhoan { get; set; } = AppConstants.TaiKhoan.TienMat;

    [Range(0, double.MaxValue)]
    public decimal Sodubandau { get; set; }

    public decimal? Hanmuctindung { get; set; }
    public short? Ngaysaoke { get; set; }
    public string? Tennganhang { get; set; }
    public string? Sotaikhoan { get; set; }
    public bool Tinhvaotongtai { get; set; } = true;
    public bool Trangthai { get; set; } = true;
}

public class DanhMucFormViewModel
{
    public int? Danhmucid { get; set; }
    public int? Danhmucchaid { get; set; }

    [Required, StringLength(100)]
    public string Tendanhmuc { get; set; } = string.Empty;

    [Required, StringLength(5)]
    public string Loaidanhmuc { get; set; } = AppConstants.GiaoDich.Chi;

    public bool Trangthai { get; set; } = true;
    public IEnumerable<SelectListItem> DanhMucChaOptions { get; set; } = [];
}

public class GiaoDichFilterViewModel
{
    public DateOnly? TuNgay { get; set; }
    public DateOnly? DenNgay { get; set; }
    public string? LoaiGiaoDich { get; set; }
    public int? TaiKhoanId { get; set; }
    public int? DanhMucId { get; set; }
    public int? NhanTuId { get; set; }
    public string? TuKhoa { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}

public class GiaoDichListItemViewModel
{
    public long Giaodichid { get; set; }
    public DateOnly Ngaygiaodich { get; set; }
    public TimeOnly? Giogiaodich { get; set; }
    public string Loaigiaodich { get; set; } = string.Empty;
    public decimal Sotien { get; set; }
    public string? Mota { get; set; }
    public string Tentaikhoan { get; set; } = string.Empty;
    public string? Tentaikhoannhan { get; set; }
    public string Tendanhmuc { get; set; } = string.Empty;
    public IReadOnlyList<string> NhanTus { get; set; } = [];
}

public class GiaoDichIndexViewModel
{
    public GiaoDichFilterViewModel Filter { get; set; } = new();
    public PagedResult<GiaoDichListItemViewModel> Items { get; set; } = new([], 0, 1, 10);
    public IEnumerable<SelectListItem> TaiKhoanOptions { get; set; } = [];
    public IEnumerable<SelectListItem> DanhMucOptions { get; set; } = [];
    public IEnumerable<SelectListItem> NhanTuOptions { get; set; } = [];
}

public record PagedResult<T>(IReadOnlyList<T> Items, int TotalItems, int Page, int PageSize)
{
    public int TotalPages => Math.Max(1, (int)Math.Ceiling(TotalItems / (double)PageSize));
    public bool HasPreviousPage => Page > 1;
    public bool HasNextPage => Page < TotalPages;
}

public class GiaoDichFormViewModel
{
    public long? Giaodichid { get; set; }

    [Required]
    public int Taikhoanid { get; set; }

    [Required]
    public int Danhmucid { get; set; }

    [Required, StringLength(15)]
    public string Loaigiaodich { get; set; } = AppConstants.GiaoDich.Chi;

    public int? Taikhoannhanid { get; set; }

    [Range(1, double.MaxValue)]
    public decimal Sotien { get; set; }

    public DateOnly Ngaygiaodich { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public TimeOnly? Giogiaodich { get; set; }
    public string? Mota { get; set; }
    public string? Hinhthucthanhtoan { get; set; }
    public string? Vitri { get; set; }
    public string? Ghichu { get; set; }
    public List<int> Nhantuids { get; set; } = [];
    public string? NhanTuMoi { get; set; }
    public IFormFileCollection? Files { get; set; }
    public IEnumerable<SelectListItem> TaiKhoanOptions { get; set; } = [];
    public IEnumerable<SelectListItem> DanhMucOptions { get; set; } = [];
    public IEnumerable<SelectListItem> NhanTuOptions { get; set; } = [];
}

public class GiaoDichDinhKyFormViewModel
{
    public int? Dinhkyid { get; set; }

    [Required]
    public int Taikhoanid { get; set; }

    [Required]
    public int Danhmucid { get; set; }

    [Required, StringLength(5)]
    public string Loaigiaodich { get; set; } = AppConstants.GiaoDich.Chi;

    [Range(1, double.MaxValue)]
    public decimal Sotien { get; set; }

    [StringLength(500)]
    public string? Mota { get; set; }

    [StringLength(15)]
    public string? Hinhthucthanhtoan { get; set; }

    [Required, StringLength(15)]
    public string Chuky { get; set; } = AppConstants.GiaoDichDinhKy.HangThang;

    public DateOnly Ngaybatdau { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public DateOnly? Ngayketthuc { get; set; }
    public DateOnly? Ngaythuchientieptheo { get; set; }
    public bool Trangthai { get; set; } = true;

    public IEnumerable<SelectListItem> TaiKhoanOptions { get; set; } = [];
    public IEnumerable<SelectListItem> DanhMucOptions { get; set; } = [];
    public IEnumerable<SelectListItem> ChuKyOptions { get; set; } = [];
}

public class GiaoDichDinhKyDetailsViewModel
{
    public Giaodichdinhky DinhKy { get; set; } = null!;
    public IReadOnlyList<Giaodich> LichSu { get; set; } = [];
}

public class NganSachFormViewModel
{
    public int? Ngansachid { get; set; }

    [Required]
    public int Danhmucid { get; set; }

    [Range(1, double.MaxValue)]
    public decimal Sotiengioihan { get; set; }

    [Range(1, 12)]
    public short Thang { get; set; } = (short)DateTime.Today.Month;

    [Range(2000, 2100)]
    public short Nam { get; set; } = (short)DateTime.Today.Year;

    public string? Ghichu { get; set; }
    public IEnumerable<SelectListItem> DanhMucOptions { get; set; } = [];
}

public class NganSachListItemViewModel
{
    public int Ngansachid { get; set; }
    public string Tendanhmuc { get; set; } = string.Empty;
    public short Thang { get; set; }
    public short Nam { get; set; }
    public decimal Sotiengioihan { get; set; }
    public decimal Sotiendachitieu { get; set; }
    public decimal PhantramSudung { get; set; }
    public string Trangthai { get; set; } = AppConstants.NganSach.BinhThuong;
}

public class MucTieuFormViewModel
{
    public int? Muctieuid { get; set; }

    [Required, StringLength(200)]
    public string Tenmuctieu { get; set; } = string.Empty;

    public string? Mota { get; set; }

    [Range(1, double.MaxValue)]
    public decimal Sotienmuctieu { get; set; }

    public decimal Sotienhientai { get; set; }
    public int? Taikhoanlienketid { get; set; }
    public DateOnly Ngaybatdau { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public DateOnly? Ngaymuctieu { get; set; }
    [Required, StringLength(15)]
    public string Loaimuctieu { get; set; } = AppConstants.MucTieu.TietKiem;

    public IEnumerable<SelectListItem> LoaiMucTieuOptions { get; set; } = [];

    public string Trangthai { get; set; } = AppConstants.MucTieu.DangThucHien;
    public IEnumerable<SelectListItem> TaiKhoanOptions { get; set; } = [];
}

public class NoVayMuonFormViewModel
{
    public int? Noid { get; set; }

    [Required, StringLength(10)]
    public string Loaino { get; set; } = AppConstants.NoVayMuon.ToiChoVay;

    [Required, StringLength(100)]
    public string Tendoitac { get; set; } = string.Empty;

    public string? Sodienthoai { get; set; }

    [Range(1, double.MaxValue)]
    public decimal Sotiengoc { get; set; }

    public decimal Laisuat { get; set; }
    public DateOnly Ngayvay { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public DateOnly? Ngaydaohan { get; set; }
    public decimal Sotiendatra { get; set; }
    public string? Mota { get; set; }
    public string Trangthai { get; set; } = AppConstants.NoVayMuon.ChuaTra;
}

public class TraNoFormViewModel
{
    public int Noid { get; set; }

    [Range(1, double.MaxValue)]
    public decimal Sotientra { get; set; }

    public DateOnly Ngaytra { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public string? Ghichu { get; set; }
}

public class NapMucTieuFormViewModel
{
    [Required]
    public int Muctieuid { get; set; }

    [Range(1, double.MaxValue)]
    public decimal Sotien { get; set; }

    [Required]
    public DateOnly Ngaynap { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    [StringLength(500)]
    public string? Ghichu { get; set; }
}

public class CauHinhNguoiDungViewModel
{
    public int Cauhinhid { get; set; }

    public bool BatThongBao { get; set; } = true;

    public bool BatThongBaoAI { get; set; } = true;

    public bool TuDongPhanLoai { get; set; } = true;

    public bool HienThiSoDuAm { get; set; } = true;

    [Range(1, 7)]
    public short NgayBatDauTuan { get; set; } = 2;

    [Range(1, 31)]
    public short NgayBatDauThang { get; set; } = 1;
}

public class BaoCaoFilterViewModel
{
    public DateOnly TuNgay { get; set; } = DateOnly.FromDateTime(new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1));
    public DateOnly DenNgay { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public string? LoaiGiaoDich { get; set; }
    public int? TaiKhoanId { get; set; }
    public int? DanhMucId { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public IEnumerable<SelectListItem> TaiKhoanOptions { get; set; } = [];
    public IEnumerable<SelectListItem> DanhMucOptions { get; set; } = [];
}

public class BaoCaoTransactionViewModel
{
    public long Giaodichid { get; set; }
    public DateOnly Ngaygiaodich { get; set; }
    public string Loaigiaodich { get; set; } = string.Empty;
    public string Tentaikhoan { get; set; } = string.Empty;
    public string Tendanhmuc { get; set; } = string.Empty;
    public string? Mota { get; set; }
    public decimal Sotien { get; set; }
}

public class BaoCaoResultViewModel
{
    public BaoCaoFilterViewModel Filter { get; set; } = new();
    public PagedResult<BaoCaoTransactionViewModel> Items { get; set; } = new([], 0, 1, 10);
    public IReadOnlyList<BaoCaoTransactionViewModel> AllItems { get; set; } = [];
    public decimal TongThu { get; set; }
    public decimal TongChi { get; set; }
    public decimal ChenhLech => TongThu - TongChi;
}

public class AIAdvisorViewModel
{
    public Khuyennghiai? KhuyenNghiHienTai { get; set; }
    public IReadOnlyList<VwTintucmoinhat> TinMoiNhat { get; set; } = [];
    public IReadOnlyList<VwTomtatvimo7ngay> TomTatViMo { get; set; } = [];
    public string Disclaimer { get; set; } = "Nội dung chỉ mang tính tham khảo, không phải tư vấn tài chính chính thức.";
}

public class AIBudgetIndexViewModel
{
    public List<AIBudgetSuggestionViewModel> Suggestions { get; set; } = [];
    public string TomTat { get; set; } = string.Empty;
    public string QuyTacApDung { get; set; } = string.Empty;
    public bool DuDuLieu { get; set; } = true;
    public short Thang { get; set; } = (short)DateTime.Today.AddMonths(1).Month;
    public short Nam { get; set; } = (short)DateTime.Today.AddMonths(1).Year;
}

public class AIBudgetSuggestionViewModel
{
    public int Danhmucid { get; set; }
    public string Tendanhmuc { get; set; } = string.Empty;
    public decimal ChiTieuTrungBinh { get; set; }
    public decimal DeXuatGioiHan { get; set; }
    public string LyDo { get; set; } = string.Empty;
    public bool ApDung { get; set; } = true;
}

public class AnomalyAlertViewModel
{
    public long Giaodichid { get; set; }
    public DateOnly Ngaygiaodich { get; set; }
    public string Mota { get; set; } = string.Empty;
    public decimal Sotien { get; set; }
    public string LyDo { get; set; } = string.Empty;
    public string MucDo { get; set; } = "Vừa";
    public int DiemRuiRo { get; set; } = 5;
}
