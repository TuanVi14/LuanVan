namespace QuanLyTaiChinhCaNhan;

public static class AppConstants
{
    public static class GiaoDich
    {
        public const string Thu = "Thu";
        public const string Chi = "Chi";
        public const string ChuyenKhoan = "ChuyenKhoan";
        public const string NguonThuCong = "ThuCong";
        public const string NguonDinhKy = "DinhKy";

        public static readonly string[] AllTypes = [Thu, Chi, ChuyenKhoan];
    }

    public static class GiaoDichDinhKy
    {
        public const string HangNgay = "HangNgay";
        public const string HangTuan = "HangTuan";
        public const string HaiTuan = "HaiTuan";
        public const string HangThang = "HangThang";
        public const string HangQuy = "HangQuy";
        public const string HangNam = "HangNam";

        public static readonly string[] AllCycles =
        [
            HangNgay,
            HangTuan,
            HaiTuan,
            HangThang,
            HangQuy,
            HangNam
        ];
    }

    public static class TaiKhoan
    {
        public const string TienMat = "TienMat";
        public const string NganHang = "NganHang";
        public const string ViDienTu = "ViDienTu";
        public const string TheTinDung = "TheTinDung";
        public const string TietKiem = "TietKiem";
        public const string Khac = "Khac";

        public static readonly string[] All =
        [
            TienMat,
            NganHang,
            ViDienTu,
            TheTinDung,
            TietKiem,
            Khac
        ];
    }

    public static class NguoiDung
    {
        public const string VaiTroUser = "User";
        public const string VaiTroAdmin = "Admin";
        public const string TrangThaiActive = "Active";
        public const string TrangThaiLocked = "Locked";
        public const string TrangThaiDeleted = "Deleted";
    }

    public static class MaXacThuc
    {
        public const string QuenMatKhau = "QuenMatKhau";
        public const string XacThuc2FA = "XacThuc2FA";
        public const short SoLanSaiToiDa = 5;
    }

    public static class ThongBao
    {
        public const string CanhBaoNganSach80 = "CanhBaoNganSach80";
        public const string CanhBaoNganSach100 = "CanhBaoNganSach100";
        public const string NhacNo = "NhacNo";
        public const string NhacDinhKy = "NhacDinhKy";
        public const string MucTieuHoanThanh = "MucTieuHoanThanh";
        public const string CanhBaoAI = "CanhBaoAI";
        public const string ThongTin = "ThongTin";
        public const string Khac = "Khac";

        public static readonly string[] All =
        [
            CanhBaoNganSach80,
            CanhBaoNganSach100,
            NhacNo,
            NhacDinhKy,
            MucTieuHoanThanh,
            CanhBaoAI,
            ThongTin,
            Khac
        ];
    }

    public static class KhuyenNghiAI
    {
        public const string CoVanViMo = "CoVanViMo";
        public const string CanhBaoChiTieu = "CanhBaoChiTieu";
        public const string DeXuatNganSach = "DeXuatNganSach";
        public const string PhanBoTaiSan = "PhanBoTaiSan";
        public const string KhanCap = "KhanCap";

        public const string NhietKeSoHai = "SoHai";
        public const string NhietKeThanTrong = "ThanTrong";
        public const string NhietKeTrungTinh = "TrungTinh";
        public const string NhietKeLacQuan = "LacQuan";
        public const string NhietKeThamLam = "ThamLam";

        public static readonly string[] AllThermometers =
        [
            NhietKeSoHai,
            NhietKeThanTrong,
            NhietKeTrungTinh,
            NhietKeLacQuan,
            NhietKeThamLam
        ];

        public const string TrangThaiActive = "Active";
        public const string TrangThaiExpired = "Expired";
        public const string TrangThaiSuperseded = "Superseded";
    }

    public static class NoVayMuon
    {
        public const string ToiVay = "ToiVay";
        public const string ToiChoVay = "ToiChoVay";
        public const string ChuaTra = "ChuaTra";
        public const string DangTra = "DangTra";
        public const string DaTra = "DaTra";
        public const string QuaHan = "QuaHan";

        public static readonly string[] AllTypes = [ToiVay, ToiChoVay];
        public static readonly string[] AllStatuses = [ChuaTra, DangTra, DaTra, QuaHan];
    }

    public static class MucTieu
    {
        public const string TietKiem = "TietKiem";
        public const string MuaSam = "MuaSam";
        public const string DuLich = "DuLich";
        public const string KhanCap = "KhanCap";
        public const string Khac = "Khac";
        public const string DangThucHien = "DangThucHien";
        public const string HoanThanh = "HoanThanh";
        public const string HuyBo = "HuyBo";

        public static readonly string[] AllTypes = [TietKiem, MuaSam, DuLich, KhanCap, Khac];
        public static readonly string[] AllStatuses = [DangThucHien, HoanThanh, HuyBo];
    }

    public static class NganSach
    {
        public const string BinhThuong = "BinhThuong";
        public const string SapVuot = "SapVuot";
        public const string VuotNganSach = "VuotNganSach";
    }

    public static class TinTucViMo
    {
        public const string MucDoThap = "Thap";
        public const string MucDoTrungBinh = "TrungBinh";
        public const string MucDoCao = "Cao";
        public const string MucDoRatCao = "RatCao";
    }

    public static class NguonTin
    {
        public const string ChinhThuc = "ChinhThuc";
        public const string BaoChi = "BaoChi";
        public const string MangXaHoi = "MangXaHoi";
        public const string Khac = "Khac";
    }
}
