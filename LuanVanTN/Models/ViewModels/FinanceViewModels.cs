using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using QuanLyTaiChinhCaNhan.Models.Entities;

namespace QuanLyTaiChinhCaNhan.Models.ViewModels;

public class DashboardViewModel
{
    public decimal TongThu { get; set; }
    public decimal TongChi { get; set; }
    public decimal ThangDu => TongThu - TongChi;
    public decimal TongSoDu { get; set; }
    public IReadOnlyList<string> ChartLabels { get; set; } = [];
    public IReadOnlyList<decimal> ThuTheoNgay { get; set; } = [];
    public IReadOnlyList<decimal> ChiTheoNgay { get; set; } = [];
    public IReadOnlyList<VwNgansach> NganSachGanDay { get; set; } = [];
    public IReadOnlyList<Thongbao> ThongBaoMoi { get; set; } = [];
}

public class TaiKhoanFormViewModel
{
    public int? Taikhoanid { get; set; }

    [Required, StringLength(100)]
    public string Tentaikhoan { get; set; } = string.Empty;

    [Required, StringLength(15)]
    public string Loaitaikhoan { get; set; } = "TienMat";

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
    public string Loaidanhmuc { get; set; } = "Chi";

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
    public string? TuKhoa { get; set; }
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
}

public class GiaoDichIndexViewModel
{
    public GiaoDichFilterViewModel Filter { get; set; } = new();
    public IReadOnlyList<GiaoDichListItemViewModel> Items { get; set; } = [];
    public IEnumerable<SelectListItem> TaiKhoanOptions { get; set; } = [];
    public IEnumerable<SelectListItem> DanhMucOptions { get; set; } = [];
}

public class GiaoDichFormViewModel
{
    public long? Giaodichid { get; set; }

    [Required]
    public int Taikhoanid { get; set; }

    [Required]
    public int Danhmucid { get; set; }

    [Required, StringLength(15)]
    public string Loaigiaodich { get; set; } = "Chi";

    public int? Taikhoannhanid { get; set; }

    [Range(1, double.MaxValue)]
    public decimal Sotien { get; set; }

    public DateOnly Ngaygiaodich { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public TimeOnly? Giogiaodich { get; set; }
    public string? Mota { get; set; }
    public string? Hinhthucthanhtoan { get; set; }
    public string? Vitri { get; set; }
    public string? Ghichu { get; set; }
    public IEnumerable<SelectListItem> TaiKhoanOptions { get; set; } = [];
    public IEnumerable<SelectListItem> DanhMucOptions { get; set; } = [];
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
    public string Trangthai { get; set; } = "Bình thường";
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
    public string Loaimuctieu { get; set; } = "TietKiem";
    public string Trangthai { get; set; } = "DangThucHien";
    public IEnumerable<SelectListItem> TaiKhoanOptions { get; set; } = [];
}

public class NoVayMuonFormViewModel
{
    public int? Noid { get; set; }

    [Required, StringLength(10)]
    public string Loaino { get; set; } = "ToiChoVay";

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
    public string Trangthai { get; set; } = "ChuaTra";
}

public class TraNoFormViewModel
{
    public int Noid { get; set; }

    [Range(1, double.MaxValue)]
    public decimal Sotientra { get; set; }

    public DateOnly Ngaytra { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public string? Ghichu { get; set; }
}

public class BaoCaoFilterViewModel
{
    public DateOnly TuNgay { get; set; } = DateOnly.FromDateTime(new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1));
    public DateOnly DenNgay { get; set; } = DateOnly.FromDateTime(DateTime.Today);
}

public class AIAdvisorViewModel
{
    public VwKhuyennghihientai? KhuyenNghiHienTai { get; set; }
    public IReadOnlyList<VwTintucmoinhat> TinMoiNhat { get; set; } = [];
    public IReadOnlyList<VwTomtatvimo7ngay> TomTatViMo { get; set; } = [];
}

public class AIBudgetSuggestionViewModel
{
    public int Danhmucid { get; set; }
    public string Tendanhmuc { get; set; } = string.Empty;
    public decimal ChiTieuTrungBinh { get; set; }
    public decimal DeXuatGioiHan { get; set; }
    public string LyDo { get; set; } = string.Empty;
}

public class AnomalyAlertViewModel
{
    public long Giaodichid { get; set; }
    public DateOnly Ngaygiaodich { get; set; }
    public string Mota { get; set; } = string.Empty;
    public decimal Sotien { get; set; }
    public string LyDo { get; set; } = string.Empty;
    public string MucDo { get; set; } = "Vừa";
}
