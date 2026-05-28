-- ============================================================
-- HỆ THỐNG QUẢN LÝ TÀI CHÍNH CÁ NHÂN + AI CỐ VẤN VĨ MÔ
-- PHIÊN BẢN v4+v5 (MERGED)
-- Sinh viên: Phạm Trần Tuấn Vĩ - MSSV: 224644 - Lớp: DH22TIN02
-- Trường Đại học Nam Cần Thơ
-- PostgreSQL 16 + pgvector (extension "vector")
--
-- Giả định hệ thống:
--   • Chỉ sử dụng đồng Việt Nam (VND)
--   • Một người dùng duy nhất / không có tính năng nhóm
--   • Module AI dùng kỹ thuật RAG (Retrieval-Augmented Generation)
--
-- DANH SÁCH BẢNG (22 bảng):
--  ── CORE (18 bảng từ v4) ────────────────────────────────────
--  1.  NguoiDung          - Tài khoản người dùng
--  2.  MaXacThuc          - OTP / 2FA / reset mật khẩu
--  3.  PhienDangNhap      - JWT session / đa thiết bị
--  4.  DanhMuc            - Danh mục thu/chi (cây 2 cấp)
--  5.  NhanTu             - Tags/nhãn tự do
--  6.  TaiKhoan           - Tài khoản tài chính
--  7.  GiaoDich           - Giao dịch thu/chi/chuyển khoản
--  8.  GiaoDich_NhanTu    - Giao dịch ↔ nhãn (N-N)
--  9.  FileDinhKem        - Hóa đơn / biên lai đính kèm
-- 10.  GiaoDichDinhKy     - Giao dịch lặp lại tự động
-- 11.  NganSach           - Ngân sách theo danh mục/tháng
-- 12.  MucTieu            - Mục tiêu tiết kiệm
-- 13.  NapMucTieu         - Lịch sử nạp/rút mục tiêu
-- 14.  No_VayMuon         - Quản lý nợ / vay mượn
-- 15.  LichSuTraNo        - Lịch sử trả nợ
-- 16.  ThongBao           - Thông báo & cảnh báo
-- 17.  AuditLog           - Lịch sử thay đổi dữ liệu
-- 18.  CauHinhNguoiDung   - Tùy chọn cá nhân
--  ── AI MODULE v5 (4 bảng RAG chuẩn) ────────────────────────
-- 19.  NguonTin           - Nguồn tin có kiểm soát độ tin cậy
-- 20.  TinTucViMo         - Metadata bài viết + kết quả phân tích
-- 21.  TinTuc_Chunk       - Đoạn văn nhỏ + vector 768 chiều (RAG core)
-- 22.  KhuyenNghiAI       - Cache khuyến nghị + audit trail
--
-- TỔNG KẾT:
--   22 bảng | 11 triggers | 8 functions | 11 views | 30 indexes
--
-- GHI CHÚ NÂNG CẤP AI (v4 → v5):
--   v4: 2 bảng AI đơn giản (TinTucViMo + KhuyenNghiAI)
--   v5: 4 bảng RAG chuẩn, tuân thủ best practice:
--     (1) Chunk nhỏ thay vì embed cả bài → giữ ngữ nghĩa chi tiết
--     (2) Nguồn tin có độ tin cậy → lọc tin rác
--     (3) Audit trail đầy đủ → debug & kiểm toán
--     (4) Feedback loop → cải tiến prompt theo thời gian
-- ============================================================

DROP DATABASE IF EXISTS quanlytaichinhcanhan;
CREATE DATABASE quanlytaichinhcanhan
    ENCODING    'UTF8'
    LC_COLLATE  'vi_VN.UTF-8'
    LC_CTYPE    'vi_VN.UTF-8'
    TEMPLATE    template0;

\c quanlytaichinhcanhan;

-- ============================================================
-- EXTENSION
-- ============================================================

-- pgvector: lưu & tìm kiếm vector ngữ nghĩa ngay trong PostgreSQL
-- Cài đặt (Ubuntu): apt install postgresql-16-pgvector
CREATE EXTENSION IF NOT EXISTS vector;


-- ============================================================
-- ── PHẦN 1: CORE MODULE (18 bảng từ v4) ────────────────────
-- ============================================================

-- ============================================================
-- 1. BẢNG NguoiDung
-- LÝ DO: Trung tâm của toàn hệ thống. Mọi bảng đều tham
-- chiếu về đây qua NguoiDungID. Lưu thông tin xác thực
-- (email/bcrypt hash), OAuth Google, trạng thái tài khoản.
-- Tách SoDienThoai riêng để hỗ trợ xác thực OTP qua SMS.
-- ============================================================
CREATE TABLE NguoiDung (
    NguoiDungID     SERIAL          PRIMARY KEY,
    HoTen           VARCHAR(100)    NOT NULL,
    Email           VARCHAR(150)    NOT NULL UNIQUE,
    MatKhauHash     VARCHAR(255)    NULL,               -- NULL nếu chỉ dùng OAuth
    AnhDaiDien      VARCHAR(500)    NULL,
    NgaySinh        DATE            NULL,
    GioiTinh        VARCHAR(10)     NULL
                        CHECK (GioiTinh IN ('Nam','Nữ','Khác')),
    GoogleID        VARCHAR(100)    NULL UNIQUE,
    VaiTro          VARCHAR(10)     NOT NULL DEFAULT 'User'
                        CHECK (VaiTro IN ('User','Admin')),
    TrangThai       VARCHAR(10)     NOT NULL DEFAULT 'Active'
                        CHECK (TrangThai IN ('Active','Locked','Deleted')),
    NgayTao         TIMESTAMP       NOT NULL DEFAULT NOW(),
    NgayCapNhat     TIMESTAMP       NOT NULL DEFAULT NOW()
);

-- ============================================================
-- 2. BẢNG MaXacThuc
-- LÝ DO: Tách riêng khỏi NguoiDung vì một người dùng có thể
-- có nhiều mã OTP cùng lúc (quên mật khẩu + xác thực email).
-- Mỗi mã có vòng đời riêng: hết hạn, đã dùng, đếm lần sai
-- để chống brute force.
-- ============================================================
CREATE TABLE MaXacThuc (
    MaXacThucID     SERIAL          PRIMARY KEY,
    NguoiDungID     INT             NOT NULL,
    LoaiMa          VARCHAR(20)     NOT NULL
                        CHECK (LoaiMa IN ('QuenMatKhau','XacThuc2FA',
                                          'XacThucEmail')),
    MaOTP           VARCHAR(10)     NOT NULL,
    NgayTao         TIMESTAMP       NOT NULL DEFAULT NOW(),
    NgayHetHan      TIMESTAMP       NOT NULL,
    DaSuDung        BOOLEAN         NOT NULL DEFAULT FALSE,
    DiaChiIP        VARCHAR(50)     NULL,
    SoLanThuSai     SMALLINT        NOT NULL DEFAULT 0,

    CONSTRAINT FK_MaXacThuc_NguoiDung FOREIGN KEY (NguoiDungID)
        REFERENCES NguoiDung(NguoiDungID) ON DELETE CASCADE
);

-- ============================================================
-- 3. BẢNG PhienDangNhap
-- LÝ DO: Người dùng đăng nhập từ nhiều thiết bị (điện thoại,
-- máy tính, tablet) cùng lúc. Bảng này cho phép xem danh
-- sách phiên đang hoạt động, đăng xuất từ xa một thiết bị
-- cụ thể, và phát hiện đăng nhập từ IP lạ.
-- ============================================================
CREATE TABLE PhienDangNhap (
    PhienID          SERIAL          PRIMARY KEY,
    NguoiDungID      INT             NOT NULL,
    RefreshToken     VARCHAR(512)    NOT NULL UNIQUE,
    ThietBi          VARCHAR(200)    NULL,              -- "iPhone 15 / iOS 17"
    TrinhDuyet       VARCHAR(100)    NULL,
    DiaChiIP         VARCHAR(50)     NULL,
    NgayTao          TIMESTAMP       NOT NULL DEFAULT NOW(),
    NgayHetHan       TIMESTAMP       NOT NULL,
    NgayHoatDongCuoi TIMESTAMP       NOT NULL DEFAULT NOW(),
    TrangThai        BOOLEAN         NOT NULL DEFAULT TRUE,

    CONSTRAINT FK_Phien_NguoiDung FOREIGN KEY (NguoiDungID)
        REFERENCES NguoiDung(NguoiDungID) ON DELETE CASCADE
);

-- ============================================================
-- 4. BẢNG DanhMuc
-- LÝ DO: Phân loại thu/chi là tính năng cốt lõi — không có
-- danh mục thì không biết tiền vào từ đâu, ra đi đâu. Cấu
-- trúc tự tham chiếu (DanhMucChaID) tạo cây 2 cấp:
--   Ăn uống → [Ăn sáng, Ăn trưa, Cà phê...]
-- NguoiDungID = NULL là danh mục hệ thống dùng chung.
-- Thêm Icon + MauSac để hiển thị đẹp trên giao diện.
-- ============================================================
CREATE TABLE DanhMuc (
    DanhMucID       SERIAL          PRIMARY KEY,
    NguoiDungID     INT             NULL,               -- NULL = hệ thống, có ID = tùy chỉnh
    TenDanhMuc      VARCHAR(100)    NOT NULL,
    LoaiDanhMuc     VARCHAR(5)      NOT NULL
                        CHECK (LoaiDanhMuc IN ('Thu','Chi')),
    DanhMucChaID    INT             NULL,
    TrangThai       BOOLEAN         NOT NULL DEFAULT TRUE,
    NgayTao         TIMESTAMP       NOT NULL DEFAULT NOW(),

    CONSTRAINT FK_DanhMuc_NguoiDung FOREIGN KEY (NguoiDungID)
        REFERENCES NguoiDung(NguoiDungID) ON DELETE SET NULL,
    CONSTRAINT FK_DanhMuc_Cha FOREIGN KEY (DanhMucChaID)
        REFERENCES DanhMuc(DanhMucID)
);

-- ============================================================
-- 5. BẢNG NhanTu (Tags)
-- LÝ DO: Danh mục là phân cấp cứng, còn nhãn là chiều lọc
-- tự do. Ví dụ: bữa ăn tối với khách hàng vừa thuộc danh
-- mục "Ăn uống" vừa mang nhãn "cong-tac" + "khach-hang".
-- Giúp tìm kiếm theo chiều ngang cắt qua nhiều danh mục.
-- ============================================================
CREATE TABLE NhanTu (
    NhanTuID        SERIAL          PRIMARY KEY,
    NguoiDungID     INT             NOT NULL,
    TenNhanTu       VARCHAR(50)     NOT NULL,
    NgayTao         TIMESTAMP       NOT NULL DEFAULT NOW(),

    CONSTRAINT UQ_NhanTu UNIQUE (NguoiDungID, TenNhanTu),
    CONSTRAINT FK_NhanTu_NguoiDung FOREIGN KEY (NguoiDungID)
        REFERENCES NguoiDung(NguoiDungID) ON DELETE CASCADE
);

-- ============================================================
-- 6. BẢNG TaiKhoan
-- LÝ DO: Người dùng có nhiều tài khoản song song — tiền mặt
-- ở ví, tiền gửi ngân hàng, ví MoMo, thẻ tín dụng. Mỗi loại
-- có đặc thù riêng (thẻ tín dụng có HanMucTinDung, ngân hàng
-- có SoTaiKhoan). TinhVaoTongTai = FALSE dùng cho thẻ tín
-- dụng — số dư âm, không nên cộng vào tổng tài sản 2 lần.
-- ============================================================
CREATE TABLE TaiKhoan (
    TaiKhoanID      SERIAL          PRIMARY KEY,
    NguoiDungID     INT             NOT NULL,
    TenTaiKhoan     VARCHAR(100)    NOT NULL,
    LoaiTaiKhoan    VARCHAR(15)     NOT NULL
                        CHECK (LoaiTaiKhoan IN ('TienMat','NganHang',
                                                'ViDienTu','TheTinDung',
                                                'TietKiem','Khac')),
    SoDu            NUMERIC(18,0)   NOT NULL DEFAULT 0,
    SoDuBanDau      NUMERIC(18,0)   NOT NULL DEFAULT 0,
    -- Thẻ tín dụng
    HanMucTinDung   NUMERIC(18,0)   NULL,
    NgaySaoKe       SMALLINT        NULL
                        CHECK (NgaySaoKe BETWEEN 1 AND 31),
    -- Ngân hàng
    TenNganHang     VARCHAR(100)    NULL,
    SoTaiKhoan      VARCHAR(30)     NULL,
    TinhVaoTongTai  BOOLEAN         NOT NULL DEFAULT TRUE,
    TrangThai       BOOLEAN         NOT NULL DEFAULT TRUE,
    NgayTao         TIMESTAMP       NOT NULL DEFAULT NOW(),
    NgayCapNhat     TIMESTAMP       NOT NULL DEFAULT NOW(),

    CONSTRAINT FK_TaiKhoan_NguoiDung FOREIGN KEY (NguoiDungID)
        REFERENCES NguoiDung(NguoiDungID) ON DELETE CASCADE
);

-- ============================================================
-- 7. BẢNG GiaoDich
-- LÝ DO: Bảng cốt lõi — mọi sự kiện tài chính là một giao
-- dịch. Ba loại:
--   Thu          → tiền vào tài khoản
--   Chi          → tiền ra khỏi tài khoản
--   ChuyenKhoan  → tiền đi từ tài khoản A sang tài khoản B
-- GioGiaoDich: giúp sắp xếp đúng thứ tự trong ngày.
-- ViTri: ghi địa điểm để phân tích chi tiêu theo khu vực.
-- MaGiaoDichNganHang: tránh import trùng khi đồng bộ sao kê.
-- ============================================================
CREATE TABLE GiaoDich (
    GiaoDichID          BIGSERIAL       PRIMARY KEY,
    NguoiDungID         INT             NOT NULL,
    TaiKhoanID          INT             NOT NULL,
    DanhMucID           INT             NOT NULL,
    LoaiGiaoDich        VARCHAR(15)     NOT NULL
                            CHECK (LoaiGiaoDich IN ('Thu','Chi','ChuyenKhoan')),
    TaiKhoanNhanID      INT             NULL,           -- chỉ dùng khi ChuyenKhoan
    SoTien              NUMERIC(18,0)   NOT NULL CHECK (SoTien > 0),
    NgayGiaoDich        DATE            NOT NULL DEFAULT CURRENT_DATE,
    GioGiaoDich         TIME            NULL,
    MoTa                VARCHAR(500)    NULL,
    HinhThucThanhToan   VARCHAR(15)     NULL
                            CHECK (HinhThucThanhToan IN (
                                'TienMat','ChuyenKhoan','TheTinDung',
                                'TheGhiNo','ViDienTu','QR','Khac')),
    ViTri               VARCHAR(200)    NULL,
    NguonDuLieu         VARCHAR(20)     NULL
                            CHECK (NguonDuLieu IN ('ThuCong','Import','DinhKy')),
    MaGiaoDichNganHang  VARCHAR(50)     NULL UNIQUE,
    GhiChu              VARCHAR(500)    NULL,
    NgayTao             TIMESTAMP       NOT NULL DEFAULT NOW(),
    NgayCapNhat         TIMESTAMP       NOT NULL DEFAULT NOW(),

    CONSTRAINT FK_GiaoDich_NguoiDung    FOREIGN KEY (NguoiDungID)
        REFERENCES NguoiDung(NguoiDungID) ON DELETE CASCADE,
    CONSTRAINT FK_GiaoDich_TaiKhoan     FOREIGN KEY (TaiKhoanID)
        REFERENCES TaiKhoan(TaiKhoanID),
    CONSTRAINT FK_GiaoDich_DanhMuc      FOREIGN KEY (DanhMucID)
        REFERENCES DanhMuc(DanhMucID),
    CONSTRAINT FK_GiaoDich_TaiKhoanNhan FOREIGN KEY (TaiKhoanNhanID)
        REFERENCES TaiKhoan(TaiKhoanID),
    CONSTRAINT CHK_ChuyenKhoan CHECK (
        (LoaiGiaoDich = 'ChuyenKhoan'
            AND TaiKhoanNhanID IS NOT NULL
            AND TaiKhoanNhanID <> TaiKhoanID)
        OR
        (LoaiGiaoDich IN ('Thu','Chi') AND TaiKhoanNhanID IS NULL)
    )
);

-- ============================================================
-- 8. BẢNG GiaoDich_NhanTu (Bảng trung gian N-N)
-- LÝ DO: Một giao dịch có thể gắn nhiều nhãn, một nhãn có
-- thể gắn nhiều giao dịch → quan hệ nhiều-nhiều bắt buộc
-- phải có bảng trung gian (vi phạm 1NF nếu dùng cột TEXT).
-- ============================================================
CREATE TABLE GiaoDich_NhanTu (
    GiaoDichID      BIGINT          NOT NULL,
    NhanTuID        INT             NOT NULL,
    NgayGan         TIMESTAMP       NOT NULL DEFAULT NOW(),

    PRIMARY KEY (GiaoDichID, NhanTuID),
    CONSTRAINT FK_GDNhanTu_GiaoDich FOREIGN KEY (GiaoDichID)
        REFERENCES GiaoDich(GiaoDichID) ON DELETE CASCADE,
    CONSTRAINT FK_GDNhanTu_NhanTu   FOREIGN KEY (NhanTuID)
        REFERENCES NhanTu(NhanTuID)    ON DELETE CASCADE
);

-- ============================================================
-- 9. BẢNG FileDinhKem
-- LÝ DO: Người dùng cần lưu ảnh hóa đơn, biên lai để đối
-- soát sau: khai thuế TNCN, hoàn tiền công tác, tranh chấp.
-- Tách riêng vì một giao dịch có thể có nhiều file.
-- IsXuLyOCR: đánh dấu đã OCR để tự động đọc số tiền từ ảnh.
-- ============================================================
CREATE TABLE FileDinhKem (
    FileID          SERIAL          PRIMARY KEY,
    GiaoDichID      BIGINT          NOT NULL,
    NguoiDungID     INT             NOT NULL,
    TenFile         VARCHAR(255)    NOT NULL,
    TenFileGoc      VARCHAR(255)    NOT NULL,
    LoaiFile        VARCHAR(50)     NOT NULL,           -- "image/jpeg", "application/pdf"
    KichThuoc       INT             NOT NULL,           -- bytes
    DuongDanLuuTru  VARCHAR(500)    NOT NULL,           -- S3 key hoặc local path
    IsXuLyOCR       BOOLEAN         NOT NULL DEFAULT FALSE,
    NgayTao         TIMESTAMP       NOT NULL DEFAULT NOW(),

    CONSTRAINT FK_File_GiaoDich  FOREIGN KEY (GiaoDichID)
        REFERENCES GiaoDich(GiaoDichID)   ON DELETE CASCADE,
    CONSTRAINT FK_File_NguoiDung FOREIGN KEY (NguoiDungID)
        REFERENCES NguoiDung(NguoiDungID) ON DELETE CASCADE
);

-- ============================================================
-- 10. BẢNG GiaoDichDinhKy
-- LÝ DO: Các khoản cố định hàng tháng (tiền nhà, điện,
-- internet, học phí...) không nên nhập tay mỗi lần. Bảng
-- này lưu "mẫu" để scheduler tự tạo giao dịch vào đúng ngày.
-- ============================================================
CREATE TABLE GiaoDichDinhKy (
    DinhKyID             SERIAL          PRIMARY KEY,
    NguoiDungID          INT             NOT NULL,
    TaiKhoanID           INT             NOT NULL,
    DanhMucID            INT             NOT NULL,
    LoaiGiaoDich         VARCHAR(5)      NOT NULL
                             CHECK (LoaiGiaoDich IN ('Thu','Chi')),
    SoTien               NUMERIC(18,0)   NOT NULL CHECK (SoTien > 0),
    MoTa                 VARCHAR(500)    NULL,
    HinhThucThanhToan    VARCHAR(15)     NULL,
    ChuKy                VARCHAR(15)     NOT NULL
                             CHECK (ChuKy IN ('HangNgay','HangTuan',
                                              'HaiTuan','HangThang',
                                              'HangQuy','HangNam')),
    NgayBatDau           DATE            NOT NULL,
    NgayKetThuc          DATE            NULL,          -- NULL = vô thời hạn
    NgayThucHienTiepTheo DATE            NULL,
    SoLanDaTao           INT             NOT NULL DEFAULT 0,
    TrangThai            BOOLEAN         NOT NULL DEFAULT TRUE,
    NgayTao              TIMESTAMP       NOT NULL DEFAULT NOW(),
    NgayCapNhat          TIMESTAMP       NOT NULL DEFAULT NOW(),

    CONSTRAINT FK_DinhKy_NguoiDung FOREIGN KEY (NguoiDungID)
        REFERENCES NguoiDung(NguoiDungID) ON DELETE CASCADE,
    CONSTRAINT FK_DinhKy_TaiKhoan  FOREIGN KEY (TaiKhoanID)
        REFERENCES TaiKhoan(TaiKhoanID),
    CONSTRAINT FK_DinhKy_DanhMuc   FOREIGN KEY (DanhMucID)
        REFERENCES DanhMuc(DanhMucID)
);

-- ============================================================
-- 11. BẢNG NganSach
-- LÝ DO: Công cụ kiểm soát chi tiêu — người dùng đặt giới
-- hạn "Tháng này ăn uống tối đa 2 triệu". Hệ thống tự động
-- cập nhật SoTienDaChiTieu qua trigger và gửi cảnh báo khi
-- chạm 80% và 100%.
-- ============================================================
CREATE TABLE NganSach (
    NganSachID      SERIAL          PRIMARY KEY,
    NguoiDungID     INT             NOT NULL,
    DanhMucID       INT             NOT NULL,
    SoTienGioiHan   NUMERIC(18,0)   NOT NULL CHECK (SoTienGioiHan > 0),
    Thang           SMALLINT        NOT NULL CHECK (Thang BETWEEN 1 AND 12),
    Nam             SMALLINT        NOT NULL CHECK (Nam >= 2000),
    SoTienDaChiTieu NUMERIC(18,0)   NOT NULL DEFAULT 0,
    CanhBao80       BOOLEAN         NOT NULL DEFAULT FALSE,
    CanhBao100      BOOLEAN         NOT NULL DEFAULT FALSE,
    GhiChu          VARCHAR(300)    NULL,
    NgayTao         TIMESTAMP       NOT NULL DEFAULT NOW(),
    NgayCapNhat     TIMESTAMP       NOT NULL DEFAULT NOW(),

    CONSTRAINT UQ_NganSach UNIQUE (NguoiDungID, DanhMucID, Thang, Nam),
    CONSTRAINT FK_NganSach_NguoiDung FOREIGN KEY (NguoiDungID)
        REFERENCES NguoiDung(NguoiDungID) ON DELETE CASCADE,
    CONSTRAINT FK_NganSach_DanhMuc   FOREIGN KEY (DanhMucID)
        REFERENCES DanhMuc(DanhMucID)
);

-- ============================================================
-- 12. BẢNG MucTieu
-- LÝ DO: Khác ngân sách (giới hạn âm), mục tiêu là đích đến
-- tích cực: "Mua xe 30 triệu", "Du lịch Đà Lạt 5 triệu".
-- TaiKhoanLienKetID cho phép "gắn" mục tiêu với một tài
-- khoản tiết kiệm cụ thể.
-- ============================================================
CREATE TABLE MucTieu (
    MucTieuID         SERIAL          PRIMARY KEY,
    NguoiDungID       INT             NOT NULL,
    TenMucTieu        VARCHAR(200)    NOT NULL,
    MoTa              VARCHAR(500)    NULL,
    SoTienMucTieu     NUMERIC(18,0)   NOT NULL CHECK (SoTienMucTieu > 0),
    SoTienHienTai     NUMERIC(18,0)   NOT NULL DEFAULT 0,
    TaiKhoanLienKetID INT             NULL,
    NgayBatDau        DATE            NOT NULL DEFAULT CURRENT_DATE,
    NgayMucTieu       DATE            NULL,
    LoaiMucTieu       VARCHAR(15)     NOT NULL DEFAULT 'TietKiem'
                          CHECK (LoaiMucTieu IN ('TietKiem','MuaSam',
                                                 'DuLich','KhanCap','Khac')),
    TrangThai         VARCHAR(15)     NOT NULL DEFAULT 'DangThucHien'
                          CHECK (TrangThai IN ('DangThucHien','HoanThanh','HuyBo')),
    NgayHoanThanh     DATE            NULL,
    Icon              VARCHAR(50)     NULL,
    MauSac            VARCHAR(10)     NULL,
    NgayTao           TIMESTAMP       NOT NULL DEFAULT NOW(),
    NgayCapNhat       TIMESTAMP       NOT NULL DEFAULT NOW(),

    CONSTRAINT FK_MucTieu_NguoiDung FOREIGN KEY (NguoiDungID)
        REFERENCES NguoiDung(NguoiDungID) ON DELETE CASCADE,
    CONSTRAINT FK_MucTieu_TaiKhoan  FOREIGN KEY (TaiKhoanLienKetID)
        REFERENCES TaiKhoan(TaiKhoanID)
);

-- ============================================================
-- 13. BẢNG NapMucTieu
-- LÝ DO: Lịch sử từng lần nạp/rút tiền vào mục tiêu. Tách
-- riêng để: (1) theo dõi tần suất tiết kiệm, (2) hỗ trợ rút
-- tiền ra (SoTien âm = rút), (3) liên kết với giao dịch
-- thực để không báo cáo chi tiêu hai lần.
-- ============================================================
CREATE TABLE NapMucTieu (
    NapMucTieuID    SERIAL          PRIMARY KEY,
    MucTieuID       INT             NOT NULL,
    NguoiDungID     INT             NOT NULL,
    GiaoDichID      BIGINT          NULL,
    SoTien          NUMERIC(18,0)   NOT NULL,           -- dương = nạp, âm = rút
    GhiChu          VARCHAR(300)    NULL,
    NgayNap         DATE            NOT NULL DEFAULT CURRENT_DATE,
    NgayTao         TIMESTAMP       NOT NULL DEFAULT NOW(),

    CONSTRAINT FK_NapMucTieu_MucTieu   FOREIGN KEY (MucTieuID)
        REFERENCES MucTieu(MucTieuID)     ON DELETE CASCADE,
    CONSTRAINT FK_NapMucTieu_NguoiDung FOREIGN KEY (NguoiDungID)
        REFERENCES NguoiDung(NguoiDungID) ON DELETE CASCADE,
    CONSTRAINT FK_NapMucTieu_GiaoDich  FOREIGN KEY (GiaoDichID)
        REFERENCES GiaoDich(GiaoDichID)   ON DELETE SET NULL
);

-- ============================================================
-- 14. BẢNG No_VayMuon
-- LÝ DO: Nợ/vay mượn có vòng đời riêng: tạo nợ → trả dần
-- → tất toán. LoaiNo phân biệt mình nợ hay mình cho vay.
-- ============================================================
CREATE TABLE No_VayMuon (
    NoID            SERIAL          PRIMARY KEY,
    NguoiDungID     INT             NOT NULL,
    LoaiNo          VARCHAR(10)     NOT NULL
                        CHECK (LoaiNo IN ('ToiVay','ToiChoVay')),
    TenDoiTac       VARCHAR(100)    NOT NULL,
    SoDienThoai     VARCHAR(20)     NULL,
    SoTienGoc       NUMERIC(18,0)   NOT NULL CHECK (SoTienGoc > 0),
    LaiSuat         NUMERIC(5,2)    NOT NULL DEFAULT 0, -- % / tháng
    NgayVay         DATE            NOT NULL,
    NgayDaoHan      DATE            NULL,
    SoTienDaTra     NUMERIC(18,0)   NOT NULL DEFAULT 0,
    MoTa            VARCHAR(500)    NULL,
    TrangThai       VARCHAR(10)     NOT NULL DEFAULT 'ChuaTra'
                        CHECK (TrangThai IN ('ChuaTra','DangTra',
                                             'DaTra','QuaHan')),
    NgayTao         TIMESTAMP       NOT NULL DEFAULT NOW(),
    NgayCapNhat     TIMESTAMP       NOT NULL DEFAULT NOW(),

    CONSTRAINT FK_No_NguoiDung FOREIGN KEY (NguoiDungID)
        REFERENCES NguoiDung(NguoiDungID) ON DELETE CASCADE
);

-- ============================================================
-- 15. BẢNG LichSuTraNo
-- LÝ DO: Một khoản nợ có thể trả nhiều lần (trả góp).
-- Mỗi lần trả là một bản ghi riêng, liên kết với giao dịch
-- chi tiền thực tế.
-- ============================================================
CREATE TABLE LichSuTraNo (
    LichSuTraNoID   SERIAL          PRIMARY KEY,
    NoID            INT             NOT NULL,
    NguoiDungID     INT             NOT NULL,
    GiaoDichID      BIGINT          NULL,
    SoTienTra       NUMERIC(18,0)   NOT NULL CHECK (SoTienTra > 0),
    NgayTra         DATE            NOT NULL DEFAULT CURRENT_DATE,
    GhiChu          VARCHAR(300)    NULL,
    NgayTao         TIMESTAMP       NOT NULL DEFAULT NOW(),

    CONSTRAINT FK_TraNo_No        FOREIGN KEY (NoID)
        REFERENCES No_VayMuon(NoID)       ON DELETE CASCADE,
    CONSTRAINT FK_TraNo_NguoiDung FOREIGN KEY (NguoiDungID)
        REFERENCES NguoiDung(NguoiDungID) ON DELETE CASCADE,
    CONSTRAINT FK_TraNo_GiaoDich  FOREIGN KEY (GiaoDichID)
        REFERENCES GiaoDich(GiaoDichID)   ON DELETE SET NULL
);

-- ============================================================
-- 16. BẢNG ThongBao
-- LÝ DO: Tập trung toàn bộ cảnh báo và thông báo hệ thống:
-- vượt ngân sách, sắp đáo hạn nợ, mục tiêu hoàn thành, nhắc
-- giao dịch định kỳ, cảnh báo rủi ro từ module AI.
-- HanhDong là deep link điều hướng đến đúng màn hình.
-- ============================================================
CREATE TABLE ThongBao (
    ThongBaoID      SERIAL          PRIMARY KEY,
    NguoiDungID     INT             NOT NULL,
    LoaiThongBao    VARCHAR(25)     NOT NULL
                        CHECK (LoaiThongBao IN (
                            'CanhBaoNganSach80','CanhBaoNganSach100',
                            'NhacNo','NhacDinhKy',
                            'MucTieuHoanThanh','CanhBaoAI','ThongTin','Khac')),
    TieuDe          VARCHAR(200)    NOT NULL,
    NoiDung         VARCHAR(1000)   NOT NULL,
    LoaiDoiTuong    VARCHAR(20)     NULL,               -- 'NganSach','No','KhuyenNghiAI'...
    DoiTuongID      INT             NULL,
    HanhDong        VARCHAR(200)    NULL,               -- deep link: "/ai-advisor/5"
    DaDoc           BOOLEAN         NOT NULL DEFAULT FALSE,
    NgayTao         TIMESTAMP       NOT NULL DEFAULT NOW(),

    CONSTRAINT FK_ThongBao_NguoiDung FOREIGN KEY (NguoiDungID)
        REFERENCES NguoiDung(NguoiDungID) ON DELETE CASCADE
);

-- ============================================================
-- 17. BẢNG AuditLog
-- LÝ DO: Mọi hệ thống tài chính cần truy vết — ai sửa giao
-- dịch nào, lúc nào, thay đổi gì. JSONB lưu snapshot trước/
-- sau giúp một trigger duy nhất phục vụ tất cả bảng.
-- ============================================================
CREATE TABLE AuditLog (
    AuditID         BIGSERIAL       PRIMARY KEY,
    NguoiDungID     INT             NULL,               -- NULL = hệ thống tự chạy
    TenBang         VARCHAR(50)     NOT NULL,
    KhoaChinhID     VARCHAR(50)     NOT NULL,
    HanhDong        VARCHAR(10)     NOT NULL
                        CHECK (HanhDong IN ('INSERT','UPDATE','DELETE')),
    DuLieuCu        JSONB           NULL,
    DuLieuMoi       JSONB           NULL,
    DiaChiIP        VARCHAR(50)     NULL,
    NgayThayDoi     TIMESTAMP       NOT NULL DEFAULT NOW(),

    CONSTRAINT FK_AuditLog_NguoiDung FOREIGN KEY (NguoiDungID)
        REFERENCES NguoiDung(NguoiDungID) ON DELETE SET NULL
);

-- ============================================================
-- 18. BẢNG CauHinhNguoiDung
-- LÝ DO: Mỗi người có thói quen khác nhau. Lưu thêm JSONB
-- (GiaTriMoRong) để thêm tùy chọn mới không cần ALTER TABLE.
-- ============================================================
CREATE TABLE CauHinhNguoiDung (
    CauHinhID           SERIAL      PRIMARY KEY,
    NguoiDungID         INT         NOT NULL UNIQUE,
    NgayBatDauTuan      SMALLINT    NOT NULL DEFAULT 2
                            CHECK (NgayBatDauTuan IN (1,2)),    -- 2=Thứ 2, 1=Chủ nhật
    NgayBatDauThang     SMALLINT    NOT NULL DEFAULT 1
                            CHECK (NgayBatDauThang BETWEEN 1 AND 28),
    HienThiSoDuAm       BOOLEAN     NOT NULL DEFAULT TRUE,
    TuDongPhanLoai      BOOLEAN     NOT NULL DEFAULT TRUE,
    BatThongBao         BOOLEAN     NOT NULL DEFAULT TRUE,
    BatThongBaoAI       BOOLEAN     NOT NULL DEFAULT TRUE,      -- bật/tắt thông báo AI
    GiaTriMoRong        JSONB       NULL DEFAULT '{}',
    NgayTao             TIMESTAMP   NOT NULL DEFAULT NOW(),
    NgayCapNhat         TIMESTAMP   NOT NULL DEFAULT NOW(),

    CONSTRAINT FK_CauHinh_NguoiDung FOREIGN KEY (NguoiDungID)
        REFERENCES NguoiDung(NguoiDungID) ON DELETE CASCADE
);


-- ============================================================
-- ── PHẦN 2: AI MODULE v5 (4 bảng RAG chuẩn) ────────────────
-- ============================================================

-- ============================================================
-- 19. BẢNG NguonTin
-- LÝ DO: Tách nguồn tin ra bảng riêng vì:
--   (1) Một nguồn có nhiều tin → chuẩn 3NF
--   (2) Độ tin cậy gán ở cấp nguồn dễ quản trị hơn cấp bài viết
--   (3) Admin có thể bật/tắt nguồn mà không sửa từng bài
--   (4) Phục vụ trọng số xếp hạng khi retrieval
--
-- Thiết kế các trường:
--   LoaiNguon        → 3 cấp: chính thức / báo chí / mạng xã hội
--   DoTinCay         → Thang 1-10, admin đặt thủ công
--                       9-10: NHNN, Tổng cục Thống kê (chính thức)
--                       7-8:  CafeF, VnEconomy, Tuổi Trẻ (báo uy tín)
--                       5-6:  Forum, Reddit, Voz (mạng xã hội)
--                       1-4:  Nguồn chưa rõ / không tin cậy
--   KichHoat         → Tắt nguồn tạm thời mà không mất data cũ
-- ============================================================
CREATE TABLE NguonTin (
    NguonTinID          SERIAL          PRIMARY KEY,
    TenNguon            VARCHAR(100)    NOT NULL UNIQUE,
    LoaiNguon           VARCHAR(20)     NOT NULL
                            CHECK (LoaiNguon IN (
                                'ChinhThuc',        -- NHNN, Bộ Tài chính, TCTK
                                'BaoChi',           -- CafeF, VnEconomy, Reuters
                                'MangXaHoi',        -- Voz, Reddit, forum
                                'Khac'
                            )),
    DoTinCay            SMALLINT        NOT NULL DEFAULT 5
                            CHECK (DoTinCay BETWEEN 1 AND 10),
    URL_Goc             VARCHAR(500)    NULL,
    MoTa                VARCHAR(500)    NULL,
    KichHoat            BOOLEAN         NOT NULL DEFAULT TRUE,
    NgayTao             TIMESTAMP       NOT NULL DEFAULT NOW()
);

COMMENT ON TABLE  NguonTin IS
    'Danh mục nguồn tin vĩ mô với độ tin cậy có kiểm soát';
COMMENT ON COLUMN NguonTin.DoTinCay IS
    '1-10: dùng làm trọng số xếp hạng khi retrieval';

-- Seed dữ liệu mẫu: các nguồn tin phổ biến tại Việt Nam
INSERT INTO NguonTin (TenNguon, LoaiNguon, DoTinCay, URL_Goc, MoTa) VALUES
    ('Ngân hàng Nhà nước Việt Nam',  'ChinhThuc', 10, 'https://sbv.gov.vn',       'Nguồn chính thức về tỷ giá, lãi suất, chính sách tiền tệ'),
    ('Tổng cục Thống kê',             'ChinhThuc', 10, 'https://gso.gov.vn',       'CPI, lạm phát, GDP, dữ liệu kinh tế chính thức'),
    ('CafeF',                         'BaoChi',     8, 'https://cafef.vn',         'Báo điện tử chuyên về tài chính, chứng khoán'),
    ('VnEconomy',                     'BaoChi',     8, 'https://vneconomy.vn',     'Thời báo Kinh tế Việt Nam'),
    ('VietnamBiz',                    'BaoChi',     7, 'https://vietnambiz.vn',    'Tin tức kinh doanh, vĩ mô'),
    ('Reuters Vietnam',               'BaoChi',     9, 'https://reuters.com',      'Hãng tin quốc tế uy tín'),
    ('Bloomberg',                     'BaoChi',     9, 'https://bloomberg.com',    'Hãng tin tài chính quốc tế'),
    ('Voz Forum',                     'MangXaHoi',  4, 'https://voz.vn',           'Diễn đàn cộng đồng - nguồn tham khảo thứ cấp');

-- ============================================================
-- 20. BẢNG TinTucViMo
-- LÝ DO: Lưu metadata bài viết gốc. KHÔNG chứa vector embedding
-- trực tiếp vì một bài báo dài sẽ được chia nhiều chunk, mỗi
-- chunk có vector riêng trong bảng TinTuc_Chunk.
--
-- Thiết kế các trường:
--   NoiDungDay       → Toàn văn bài báo (có thể dài)
--   TomTatAI         → Tóm tắt do AI sinh (Bước 1 - Lọc nhiễu)
--   PhanLoai         → Chủ đề chính để pre-filter khi retrieval
--   DiemCamXuc       → Sentiment -5 đến +5 (thang số nguyên)
--   NgayXuatBan vs NgayThuThap → Tách riêng vì có thể lệch
--   DaXuLy           → Cờ đánh dấu đã chunk + embed chưa
-- ============================================================
CREATE TABLE TinTucViMo (
    TinTucID            SERIAL          PRIMARY KEY,
    NguonTinID          INT             NOT NULL,

    -- Nội dung gốc
    TieuDe              VARCHAR(500)    NOT NULL,
    NoiDungDay          TEXT            NOT NULL,
    TomTatAI            TEXT            NULL,               -- AI sinh sau khi lọc
    URL                 VARCHAR(1000)   NOT NULL UNIQUE,

    -- Phân loại chủ đề
    PhanLoai            VARCHAR(20)     NOT NULL
                            CHECK (PhanLoai IN (
                                'Vang',         -- giá vàng SJC, vàng thế giới
                                'TyGia',        -- USD/VND, EUR, JPY
                                'LaiSuat',      -- NHNN, FED, lãi suất tiết kiệm
                                'LamPhat',      -- CPI, lạm phát
                                'ChungKhoan',   -- VN-Index, cổ phiếu
                                'BatDongSan',   -- thị trường nhà đất
                                'DiaChinhTri',  -- xung đột, bầu cử, chính sách
                                'DauTho',       -- giá dầu Brent/WTI
                                'Khac'
                            )),

    -- Kết quả phân tích AI
    DiemCamXuc          SMALLINT        NULL                -- sentiment -5..+5
                            CHECK (DiemCamXuc BETWEEN -5 AND 5),
    MucDoTacDong        VARCHAR(10)     NULL
                            CHECK (MucDoTacDong IN ('Thap','TrungBinh','Cao','RatCao')),
    TuKhoaChinh         VARCHAR(500)    NULL,               -- keywords AI trích

    -- Thời gian
    NgayXuatBan         TIMESTAMP       NOT NULL,
    NgayThuThap         TIMESTAMP       NOT NULL DEFAULT NOW(),

    -- Trạng thái pipeline
    DaXuLy              BOOLEAN         NOT NULL DEFAULT FALSE,  -- đã chunk+embed
    NgayXuLy            TIMESTAMP       NULL,

    CONSTRAINT FK_TinTuc_NguonTin FOREIGN KEY (NguonTinID)
        REFERENCES NguonTin(NguonTinID) ON DELETE RESTRICT
);

COMMENT ON TABLE  TinTucViMo IS
    'RAG Bước 1: Metadata bài viết thu thập tự động, chờ chia chunk & embed';
COMMENT ON COLUMN TinTucViMo.DiemCamXuc IS
    'Sentiment thang -5..+5: -5=cực kỳ bi quan, 0=trung lập, +5=cực kỳ lạc quan';

-- ============================================================
-- 21. BẢNG TinTuc_Chunk ★ TRUNG TÂM RAG
-- LÝ DO: Đây là bảng quan trọng nhất của pipeline RAG.
-- Một bài báo 2000 từ KHÔNG nên embed thành 1 vector duy nhất:
--   • Vector đơn bị "pha loãng" ý nghĩa, retrieval kém chính xác
--   • Không định vị được đoạn nào liên quan đến câu hỏi
-- Giải pháp: chia bài thành các chunk 300-500 từ (overlap 50 từ
-- ở ranh giới để giữ ngữ cảnh), mỗi chunk 1 vector 768 chiều.
--
-- Thiết kế:
--   ThuTu            → 0,1,2,... thứ tự chunk trong bài
--   SoToken          → Tracking chi phí embedding API
--   Embedding        → vector(768): tương thích text-embedding-004
--                       (Google) hoặc paraphrase-multilingual (HF)
--   ON DELETE CASCADE → Xóa bài gốc → xóa tất cả chunk
-- ============================================================
CREATE TABLE TinTuc_Chunk (
    ChunkID             SERIAL          PRIMARY KEY,
    TinTucID            INT             NOT NULL,
    ThuTu               SMALLINT        NOT NULL,           -- 0, 1, 2,...
    NoiDungChunk        TEXT            NOT NULL,
    SoToken             SMALLINT        NOT NULL,
    Embedding           vector(768)     NOT NULL,
    NgayTao             TIMESTAMP       NOT NULL DEFAULT NOW(),

    CONSTRAINT UQ_Chunk_TinTuc_ThuTu UNIQUE (TinTucID, ThuTu),
    CONSTRAINT FK_Chunk_TinTuc FOREIGN KEY (TinTucID)
        REFERENCES TinTucViMo(TinTucID) ON DELETE CASCADE
);

COMMENT ON TABLE  TinTuc_Chunk IS
    'RAG Bước 2: Đoạn văn nhỏ + vector ngữ nghĩa, phục vụ semantic search';
COMMENT ON COLUMN TinTuc_Chunk.Embedding IS
    '768D vector - tìm kiếm bằng toán tử <=> (cosine distance)';

-- ============================================================
-- 22. BẢNG KhuyenNghiAI
-- LÝ DO: Lưu toàn bộ khuyến nghị AI đã sinh cho từng user.
-- Phục vụ 4 mục đích đồng thời:
--   (1) Cache 12h: tránh gọi LLM API lặp lại (tốn tiền + chậm)
--   (2) Audit trail: lưu prompt + model + token để debug
--   (3) Feedback loop: thu phản hồi user để cải tiến prompt
--   (4) Quản lý vòng đời: tin vĩ mô cũ nhanh, cần expire
--
-- Thiết kế các trường:
--   LoaiKhuyenNghi   → Phân loại để query nhanh + UI phân nhóm
--   PromptGui        → Full prompt đã gửi (để reproduce bug)
--   TinTucThamKhao   → Array ChunkID đã dùng làm ngữ cảnh
--   KichBanJSON      → Output parse được thành ViewModel C#
--   PhanHoiNguoiDung → -1 (tệ) / 0 (chưa phản hồi) / +1 (tốt)
--   TrangThai        → Active/Expired/Superseded (có bản mới hơn)
-- ============================================================
CREATE TABLE KhuyenNghiAI (
    KhuyenNghiID        SERIAL          PRIMARY KEY,
    NguoiDungID         INT             NOT NULL,

    -- Phân loại khuyến nghị
    LoaiKhuyenNghi      VARCHAR(30)     NOT NULL DEFAULT 'CoVanViMo'
                            CHECK (LoaiKhuyenNghi IN (
                                'CoVanViMo',        -- phân tích vĩ mô tổng quan
                                'CanhBaoChiTieu',   -- vượt ngân sách
                                'DeXuatNganSach',   -- đề xuất ngân sách tháng sau
                                'PhanBoTaiSan',     -- tái cơ cấu danh mục
                                'KhanCap'           -- cảnh báo rủi ro cao
                            )),

    -- ===== INPUT (để audit & reproduce) =====
    PromptGui           TEXT            NOT NULL,           -- full prompt đã gửi LLM
    TinTucThamKhao      INTEGER[]       NULL,               -- mảng ChunkID đã dùng
    HoSoSnapshot        JSONB           NULL,               -- snapshot hồ sơ user

    -- ===== OUTPUT từ LLM =====
    TomTatNgan          VARCHAR(500)    NOT NULL,           -- cho dashboard
    KichBanJSON         JSONB           NOT NULL,           -- mảng kịch bản chi tiết
    NhietKeTT           VARCHAR(15)     NULL
                            CHECK (NhietKeTT IN (
                                'SoHai','ThanTrong','TrungTinh','LacQuan','ThamLam'
                            )),
    DiemRuiRo           SMALLINT        NULL
                            CHECK (DiemRuiRo BETWEEN 1 AND 10),

    -- ===== METADATA LLM (tracking chi phí) =====
    MoHinhLLM           VARCHAR(50)     NOT NULL,           -- 'gemini-1.5-flash',...
    SoTokenDung         INT             NULL,               -- tổng tokens dùng
    ThoiGianXuLyMs      INT             NULL,               -- milliseconds

    -- ===== FEEDBACK NGƯỜI DÙNG =====
    PhanHoiNguoiDung    SMALLINT        NOT NULL DEFAULT 0
                            CHECK (PhanHoiNguoiDung IN (-1, 0, 1)),
    GhiChuPhanHoi       VARCHAR(500)    NULL,

    -- ===== VÒNG ĐỜI =====
    TrangThai           VARCHAR(15)     NOT NULL DEFAULT 'Active'
                            CHECK (TrangThai IN ('Active','Expired','Superseded')),
    SoLanXem            INT             NOT NULL DEFAULT 0,
    NgayTao             TIMESTAMP       NOT NULL DEFAULT NOW(),
    NgayHetHan          TIMESTAMP       NOT NULL,           -- NgayTao + INTERVAL '12 hours'

    CONSTRAINT FK_KhuyenNghi_NguoiDung FOREIGN KEY (NguoiDungID)
        REFERENCES NguoiDung(NguoiDungID) ON DELETE CASCADE
);

COMMENT ON TABLE  KhuyenNghiAI IS
    'RAG Bước 3: Cache khuyến nghị AI + audit trail + feedback. Hết hạn sau 12h';
COMMENT ON COLUMN KhuyenNghiAI.KichBanJSON IS
    'Disclaimer: Chỉ mang tính tham khảo, KHÔNG phải tư vấn tài chính chính thức';
COMMENT ON COLUMN KhuyenNghiAI.TinTucThamKhao IS
    'Mảng ChunkID đã dùng làm ngữ cảnh RAG, cho phép trace nguồn';


-- ============================================================
-- ── PHẦN 3: INDEXES ─────────────────────────────────────────
-- ============================================================

-- ── Core indexes (từ v4) ─────────────────────────────────────

-- GiaoDich — bảng truy vấn nhiều nhất
CREATE INDEX IDX_GD_NguoiDung_Ngay  ON GiaoDich (NguoiDungID, NgayGiaoDich DESC);
CREATE INDEX IDX_GD_TaiKhoan        ON GiaoDich (TaiKhoanID);
CREATE INDEX IDX_GD_DanhMuc         ON GiaoDich (DanhMucID);
CREATE INDEX IDX_GD_LoaiGiaoDich    ON GiaoDich (NguoiDungID, LoaiGiaoDich);
CREATE INDEX IDX_GD_ThangNam        ON GiaoDich (NguoiDungID,
                                        EXTRACT(YEAR  FROM NgayGiaoDich),
                                        EXTRACT(MONTH FROM NgayGiaoDich));
CREATE INDEX IDX_GD_MaNganHang      ON GiaoDich (MaGiaoDichNganHang)
                                        WHERE MaGiaoDichNganHang IS NOT NULL;
-- NganSach
CREATE INDEX IDX_NS_ThangNam        ON NganSach (NguoiDungID, Nam, Thang);

-- MucTieu
CREATE INDEX IDX_MucTieu_TrangThai  ON MucTieu (NguoiDungID, TrangThai);

-- No_VayMuon
CREATE INDEX IDX_No_TrangThai       ON No_VayMuon (NguoiDungID, TrangThai);
CREATE INDEX IDX_No_DaoHan          ON No_VayMuon (NgayDaoHan)
                                        WHERE TrangThai IN ('ChuaTra','DangTra');

-- ThongBao
CREATE INDEX IDX_ThongBao_ChuaDoc   ON ThongBao (NguoiDungID, DaDoc, NgayTao DESC);

-- AuditLog
CREATE INDEX IDX_Audit_NguoiDung    ON AuditLog (NguoiDungID, NgayThayDoi DESC);
CREATE INDEX IDX_Audit_Bang         ON AuditLog (TenBang, KhoaChinhID);

-- DanhMuc
CREATE INDEX IDX_DanhMuc_Loai       ON DanhMuc (NguoiDungID, LoaiDanhMuc);

-- GiaoDichDinhKy — scheduler
CREATE INDEX IDX_DinhKy_TiepTheo    ON GiaoDichDinhKy (NgayThucHienTiepTheo)
                                        WHERE TrangThai = TRUE;
-- MaXacThuc
CREATE INDEX IDX_MaXacThuc_OTP      ON MaXacThuc (NguoiDungID, LoaiMa, DaSuDung);

-- NhanTu
CREATE INDEX IDX_GDNhanTu_NhanTu    ON GiaoDich_NhanTu (NhanTuID);

-- ── AI MODULE v5 indexes ─────────────────────────────────────

-- NguonTin: lọc nguồn đang hoạt động
CREATE INDEX IDX_NguonTin_KichHoat     ON NguonTin (KichHoat, DoTinCay DESC)
                                       WHERE KichHoat = TRUE;

-- TinTucViMo: các pattern truy vấn chính
CREATE INDEX IDX_TinTuc_PhanLoai_Ngay  ON TinTucViMo (PhanLoai, NgayXuatBan DESC);
CREATE INDEX IDX_TinTuc_Nguon_Ngay     ON TinTucViMo (NguonTinID, NgayXuatBan DESC);
CREATE INDEX IDX_TinTuc_ChuaXuLy       ON TinTucViMo (DaXuLy, NgayThuThap)
                                       WHERE DaXuLy = FALSE;
CREATE INDEX IDX_TinTuc_TacDong        ON TinTucViMo (MucDoTacDong, NgayXuatBan DESC)
                                       WHERE MucDoTacDong IN ('Cao','RatCao');

-- TinTuc_Chunk: HNSW cho tìm kiếm vector
-- (HNSW nhanh hơn IVFFlat khi data < 1M rows, phù hợp đồ án)
-- Toán tử <=> = cosine distance (giá trị nhỏ = giống nhau hơn)
CREATE INDEX IDX_Chunk_Embedding       ON TinTuc_Chunk
                                       USING hnsw (Embedding vector_cosine_ops)
                                       WITH (m = 16, ef_construction = 64);
CREATE INDEX IDX_Chunk_TinTuc          ON TinTuc_Chunk (TinTucID, ThuTu);

-- KhuyenNghiAI: truy vấn cache + lịch sử
CREATE INDEX IDX_KhuyenNghi_User_Active ON KhuyenNghiAI (NguoiDungID, NgayTao DESC)
                                        WHERE TrangThai = 'Active';
CREATE INDEX IDX_KhuyenNghi_HetHan      ON KhuyenNghiAI (NgayHetHan)
                                        WHERE TrangThai = 'Active';


-- ============================================================
-- ── PHẦN 4: TRIGGERS ────────────────────────────────────────
-- ============================================================

-- ── Core triggers (từ v4) ────────────────────────────────────

-- 1. Cập nhật số dư tài khoản khi INSERT giao dịch
CREATE OR REPLACE FUNCTION fn_SoDu_Insert()
RETURNS TRIGGER AS $$
BEGIN
    CASE NEW.LoaiGiaoDich
        WHEN 'Thu' THEN
            UPDATE TaiKhoan SET SoDu = SoDu + NEW.SoTien, NgayCapNhat = NOW()
            WHERE TaiKhoanID = NEW.TaiKhoanID;
        WHEN 'Chi' THEN
            UPDATE TaiKhoan SET SoDu = SoDu - NEW.SoTien, NgayCapNhat = NOW()
            WHERE TaiKhoanID = NEW.TaiKhoanID;
        WHEN 'ChuyenKhoan' THEN
            UPDATE TaiKhoan SET SoDu = SoDu - NEW.SoTien, NgayCapNhat = NOW()
            WHERE TaiKhoanID = NEW.TaiKhoanID;
            UPDATE TaiKhoan SET SoDu = SoDu + NEW.SoTien, NgayCapNhat = NOW()
            WHERE TaiKhoanID = NEW.TaiKhoanNhanID;
    END CASE;
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_SoDu_Insert
AFTER INSERT ON GiaoDich
FOR EACH ROW EXECUTE FUNCTION fn_SoDu_Insert();

-- 2. Hoàn tác số dư khi DELETE giao dịch
CREATE OR REPLACE FUNCTION fn_SoDu_Delete()
RETURNS TRIGGER AS $$
BEGIN
    CASE OLD.LoaiGiaoDich
        WHEN 'Thu' THEN
            UPDATE TaiKhoan SET SoDu = SoDu - OLD.SoTien, NgayCapNhat = NOW()
            WHERE TaiKhoanID = OLD.TaiKhoanID;
        WHEN 'Chi' THEN
            UPDATE TaiKhoan SET SoDu = SoDu + OLD.SoTien, NgayCapNhat = NOW()
            WHERE TaiKhoanID = OLD.TaiKhoanID;
        WHEN 'ChuyenKhoan' THEN
            UPDATE TaiKhoan SET SoDu = SoDu + OLD.SoTien, NgayCapNhat = NOW()
            WHERE TaiKhoanID = OLD.TaiKhoanID;
            UPDATE TaiKhoan SET SoDu = SoDu - OLD.SoTien, NgayCapNhat = NOW()
            WHERE TaiKhoanID = OLD.TaiKhoanNhanID;
    END CASE;
    RETURN OLD;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_SoDu_Delete
AFTER DELETE ON GiaoDich
FOR EACH ROW EXECUTE FUNCTION fn_SoDu_Delete();

-- 3. Cập nhật số dư khi UPDATE giao dịch (hoàn tác cũ + áp mới)
CREATE OR REPLACE FUNCTION fn_SoDu_Update()
RETURNS TRIGGER AS $$
BEGIN
    -- Hoàn tác giao dịch cũ
    CASE OLD.LoaiGiaoDich
        WHEN 'Thu' THEN
            UPDATE TaiKhoan SET SoDu = SoDu - OLD.SoTien WHERE TaiKhoanID = OLD.TaiKhoanID;
        WHEN 'Chi' THEN
            UPDATE TaiKhoan SET SoDu = SoDu + OLD.SoTien WHERE TaiKhoanID = OLD.TaiKhoanID;
        WHEN 'ChuyenKhoan' THEN
            UPDATE TaiKhoan SET SoDu = SoDu + OLD.SoTien WHERE TaiKhoanID = OLD.TaiKhoanID;
            UPDATE TaiKhoan SET SoDu = SoDu - OLD.SoTien WHERE TaiKhoanID = OLD.TaiKhoanNhanID;
    END CASE;
    -- Áp dụng giao dịch mới
    CASE NEW.LoaiGiaoDich
        WHEN 'Thu' THEN
            UPDATE TaiKhoan SET SoDu = SoDu + NEW.SoTien WHERE TaiKhoanID = NEW.TaiKhoanID;
        WHEN 'Chi' THEN
            UPDATE TaiKhoan SET SoDu = SoDu - NEW.SoTien WHERE TaiKhoanID = NEW.TaiKhoanID;
        WHEN 'ChuyenKhoan' THEN
            UPDATE TaiKhoan SET SoDu = SoDu - NEW.SoTien WHERE TaiKhoanID = NEW.TaiKhoanID;
            UPDATE TaiKhoan SET SoDu = SoDu + NEW.SoTien WHERE TaiKhoanID = NEW.TaiKhoanNhanID;
    END CASE;
    UPDATE TaiKhoan SET NgayCapNhat = NOW()
    WHERE TaiKhoanID IN (OLD.TaiKhoanID, NEW.TaiKhoanID,
                         OLD.TaiKhoanNhanID, NEW.TaiKhoanNhanID);
    NEW.NgayCapNhat := NOW();
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_SoDu_Update
BEFORE UPDATE ON GiaoDich
FOR EACH ROW EXECUTE FUNCTION fn_SoDu_Update();

-- 4. Tự động cập nhật ngân sách + tạo cảnh báo sau mỗi giao dịch Chi
CREATE OR REPLACE FUNCTION fn_NganSach_Auto()
RETURNS TRIGGER AS $$
DECLARE
    v_UID   INT;
    v_DM    INT;
    v_Thang SMALLINT;
    v_Nam   SMALLINT;
    v_Tong  NUMERIC(18,0);
    v_GH    NUMERIC(18,0);
    v_Tyle  NUMERIC(5,1);
    v_cb80  BOOLEAN;
    v_cb100 BOOLEAN;
    v_tenDM VARCHAR(100);
BEGIN
    IF TG_OP = 'DELETE' THEN
        IF OLD.LoaiGiaoDich <> 'Chi' THEN RETURN OLD; END IF;
        v_UID   := OLD.NguoiDungID; v_DM    := OLD.DanhMucID;
        v_Thang := EXTRACT(MONTH FROM OLD.NgayGiaoDich);
        v_Nam   := EXTRACT(YEAR  FROM OLD.NgayGiaoDich);
    ELSE
        IF NEW.LoaiGiaoDich <> 'Chi' THEN RETURN NEW; END IF;
        v_UID   := NEW.NguoiDungID; v_DM    := NEW.DanhMucID;
        v_Thang := EXTRACT(MONTH FROM NEW.NgayGiaoDich);
        v_Nam   := EXTRACT(YEAR  FROM NEW.NgayGiaoDich);
    END IF;

    SELECT COALESCE(SUM(g.SoTien), 0) INTO v_Tong
    FROM GiaoDich g JOIN DanhMuc d ON g.DanhMucID = d.DanhMucID
    WHERE g.NguoiDungID = v_UID AND g.LoaiGiaoDich = 'Chi'
      AND EXTRACT(MONTH FROM g.NgayGiaoDich) = v_Thang
      AND EXTRACT(YEAR  FROM g.NgayGiaoDich) = v_Nam
      AND (g.DanhMucID = v_DM OR d.DanhMucChaID = v_DM);

    UPDATE NganSach SET SoTienDaChiTieu = v_Tong, NgayCapNhat = NOW()
    WHERE NguoiDungID = v_UID AND DanhMucID = v_DM
      AND Thang = v_Thang AND Nam = v_Nam;

    SELECT SoTienGioiHan, CanhBao80, CanhBao100
    INTO v_GH, v_cb80, v_cb100
    FROM NganSach
    WHERE NguoiDungID = v_UID AND DanhMucID = v_DM
      AND Thang = v_Thang AND Nam = v_Nam;

    IF NOT FOUND OR v_GH = 0 THEN
        RETURN COALESCE(NEW, OLD);
    END IF;

    SELECT TenDanhMuc INTO v_tenDM FROM DanhMuc WHERE DanhMucID = v_DM;
    v_Tyle := v_Tong * 100.0 / v_GH;

    IF v_Tyle >= 100 AND NOT v_cb100 THEN
        UPDATE NganSach SET CanhBao100 = TRUE WHERE NguoiDungID = v_UID
            AND DanhMucID = v_DM AND Thang = v_Thang AND Nam = v_Nam;
        INSERT INTO ThongBao (NguoiDungID, LoaiThongBao, TieuDe, NoiDung,
            LoaiDoiTuong, HanhDong)
        VALUES (v_UID, 'CanhBaoNganSach100',
            '🚨 Vượt ngân sách: ' || v_tenDM,
            'Bạn đã chi ' || TO_CHAR(v_Tong,'FM999,999,999') ||
            'đ / ' || TO_CHAR(v_GH,'FM999,999,999') || 'đ cho danh mục ' || v_tenDM,
            'NganSach', '/ngan-sach');
    ELSIF v_Tyle >= 80 AND NOT v_cb80 THEN
        UPDATE NganSach SET CanhBao80 = TRUE WHERE NguoiDungID = v_UID
            AND DanhMucID = v_DM AND Thang = v_Thang AND Nam = v_Nam;
        INSERT INTO ThongBao (NguoiDungID, LoaiThongBao, TieuDe, NoiDung,
            LoaiDoiTuong, HanhDong)
        VALUES (v_UID, 'CanhBaoNganSach80',
            '⚠️ Sắp vượt ngân sách: ' || v_tenDM,
            'Đã dùng ' || ROUND(v_Tyle, 0) || '% ngân sách ' || v_tenDM,
            'NganSach', '/ngan-sach');
    END IF;

    RETURN COALESCE(NEW, OLD);
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_NganSach_Auto
AFTER INSERT OR UPDATE OR DELETE ON GiaoDich
FOR EACH ROW EXECUTE FUNCTION fn_NganSach_Auto();

-- 5. Cập nhật nợ khi có lần trả mới
CREATE OR REPLACE FUNCTION fn_CapNhatNo()
RETURNS TRIGGER AS $$
BEGIN
    UPDATE No_VayMuon
    SET SoTienDaTra = (
            SELECT COALESCE(SUM(SoTienTra),0)
            FROM LichSuTraNo WHERE NoID = NEW.NoID
        ),
        NgayCapNhat = NOW()
    WHERE NoID = NEW.NoID;

    UPDATE No_VayMuon
    SET TrangThai = CASE
        WHEN SoTienDaTra >= SoTienGoc THEN 'DaTra'
        WHEN SoTienDaTra > 0          THEN 'DangTra'
        ELSE 'ChuaTra' END
    WHERE NoID = NEW.NoID;

    IF (SELECT TrangThai FROM No_VayMuon WHERE NoID = NEW.NoID) = 'DaTra' THEN
        INSERT INTO ThongBao (NguoiDungID, LoaiThongBao, TieuDe, NoiDung,
            LoaiDoiTuong, DoiTuongID, HanhDong)
        SELECT NEW.NguoiDungID, 'ThongTin',
               '✅ Đã tất toán nợ',
               'Khoản ' || CASE LoaiNo
                    WHEN 'ToiVay' THEN 'vay từ '
                    ELSE 'cho vay với ' END
               || TenDoiTac || ' đã trả xong.',
               'No', NEW.NoID, '/no-vay-muon'
        FROM No_VayMuon WHERE NoID = NEW.NoID;
    END IF;
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_CapNhatNo
AFTER INSERT ON LichSuTraNo
FOR EACH ROW EXECUTE FUNCTION fn_CapNhatNo();

-- 6. Cập nhật mục tiêu khi nạp tiền
CREATE OR REPLACE FUNCTION fn_CapNhatMucTieu()
RETURNS TRIGGER AS $$
DECLARE
    v_HT NUMERIC(18,0);
    v_MT NUMERIC(18,0);
BEGIN
    SELECT COALESCE(SUM(SoTien),0) INTO v_HT
    FROM NapMucTieu WHERE MucTieuID = NEW.MucTieuID;

    UPDATE MucTieu SET SoTienHienTai = v_HT, NgayCapNhat = NOW()
    WHERE MucTieuID = NEW.MucTieuID;

    SELECT SoTienMucTieu INTO v_MT FROM MucTieu WHERE MucTieuID = NEW.MucTieuID;
    IF v_HT >= v_MT THEN
        UPDATE MucTieu
        SET TrangThai = 'HoanThanh', NgayHoanThanh = CURRENT_DATE
        WHERE MucTieuID = NEW.MucTieuID AND TrangThai = 'DangThucHien';

        INSERT INTO ThongBao (NguoiDungID, LoaiThongBao, TieuDe, NoiDung,
            LoaiDoiTuong, DoiTuongID, HanhDong)
        SELECT NEW.NguoiDungID, 'MucTieuHoanThanh',
               '🎉 Hoàn thành mục tiêu!',
               'Bạn đã đạt mục tiêu "' || TenMucTieu || '"! Chúc mừng!',
               'MucTieu', NEW.MucTieuID, '/muc-tieu'
        FROM MucTieu WHERE MucTieuID = NEW.MucTieuID;
    END IF;
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_CapNhatMucTieu
AFTER INSERT OR UPDATE ON NapMucTieu
FOR EACH ROW EXECUTE FUNCTION fn_CapNhatMucTieu();

-- 7. Ghi AuditLog tự động cho bảng GiaoDich
CREATE OR REPLACE FUNCTION fn_Audit_GiaoDich()
RETURNS TRIGGER AS $$
BEGIN
    INSERT INTO AuditLog (NguoiDungID, TenBang, KhoaChinhID, HanhDong, DuLieuCu, DuLieuMoi)
    VALUES (
        COALESCE(NEW.NguoiDungID, OLD.NguoiDungID),
        'GiaoDich',
        COALESCE(NEW.GiaoDichID, OLD.GiaoDichID)::TEXT,
        TG_OP,
        CASE WHEN TG_OP <> 'INSERT' THEN row_to_json(OLD)::JSONB END,
        CASE WHEN TG_OP <> 'DELETE' THEN row_to_json(NEW)::JSONB END
    );
    RETURN COALESCE(NEW, OLD);
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_Audit_GiaoDich
AFTER INSERT OR UPDATE OR DELETE ON GiaoDich
FOR EACH ROW EXECUTE FUNCTION fn_Audit_GiaoDich();

-- 8. Tự động tạo ThongBao khi KhuyenNghiAI mới có rủi ro cao
-- LÝ DO: Khi AI sinh ra khuyến nghị DiemRuiRo >= 8 hoặc loại
-- 'KhanCap', đẩy thông báo ngay mà không cần user vào dashboard.
-- Kiểm tra BatThongBaoAI trong CauHinhNguoiDung trước khi gửi.
CREATE OR REPLACE FUNCTION fn_KhuyenNghi_ThongBao()
RETURNS TRIGGER AS $$
DECLARE
    v_BatThongBao BOOLEAN;
BEGIN
    SELECT BatThongBaoAI INTO v_BatThongBao
    FROM CauHinhNguoiDung WHERE NguoiDungID = NEW.NguoiDungID;

    IF COALESCE(v_BatThongBao, TRUE) AND
       (NEW.DiemRuiRo >= 8 OR NEW.LoaiKhuyenNghi = 'KhanCap')
    THEN
        INSERT INTO ThongBao (
            NguoiDungID, LoaiThongBao, TieuDe, NoiDung,
            LoaiDoiTuong, DoiTuongID, HanhDong
        ) VALUES (
            NEW.NguoiDungID,
            'CanhBaoAI',
            '⚠️ AI Cảnh báo: ' || CASE NEW.LoaiKhuyenNghi
                WHEN 'KhanCap'          THEN 'Cảnh báo khẩn về tài chính'
                WHEN 'PhanBoTaiSan'     THEN 'Nên xem xét lại cơ cấu tài sản'
                ELSE 'Thị trường biến động mạnh'
            END,
            COALESCE(NEW.TomTatNgan,
                'Điểm rủi ro: ' || NEW.DiemRuiRo || '/10. Xem phân tích chi tiết.'),
            'KhuyenNghiAI',
            NEW.KhuyenNghiID,
            '/ai-advisor/' || NEW.KhuyenNghiID
        );
    END IF;
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_KhuyenNghi_ThongBao
AFTER INSERT ON KhuyenNghiAI
FOR EACH ROW EXECUTE FUNCTION fn_KhuyenNghi_ThongBao();

-- ── AI MODULE v5 triggers ─────────────────────────────────────

-- 9. Tự động set NgayHetHan = NgayTao + 12 giờ khi INSERT
-- LÝ DO: Đảm bảo cache luôn có thời hạn, tránh sót.
CREATE OR REPLACE FUNCTION fn_KhuyenNghi_SetHetHan()
RETURNS TRIGGER AS $$
BEGIN
    IF NEW.NgayHetHan IS NULL THEN
        NEW.NgayHetHan := NEW.NgayTao + INTERVAL '12 hours';
    END IF;
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER TRG_KhuyenNghi_SetHetHan
    BEFORE INSERT ON KhuyenNghiAI
    FOR EACH ROW EXECUTE FUNCTION fn_KhuyenNghi_SetHetHan();

-- 10. Khi INSERT khuyến nghị mới cùng loại cho cùng user
-- → đánh dấu các khuyến nghị Active cũ thành 'Superseded'
-- LÝ DO: Tránh user thấy nhiều bản khuyến nghị cùng loại cùng lúc.
CREATE OR REPLACE FUNCTION fn_KhuyenNghi_ThayThe()
RETURNS TRIGGER AS $$
BEGIN
    UPDATE KhuyenNghiAI
       SET TrangThai = 'Superseded'
     WHERE NguoiDungID    = NEW.NguoiDungID
       AND LoaiKhuyenNghi = NEW.LoaiKhuyenNghi
       AND TrangThai      = 'Active'
       AND KhuyenNghiID  <> NEW.KhuyenNghiID;
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER TRG_KhuyenNghi_ThayThe
    AFTER INSERT ON KhuyenNghiAI
    FOR EACH ROW EXECUTE FUNCTION fn_KhuyenNghi_ThayThe();

-- 11. Tự động cập nhật DaXuLy và NgayXuLy khi tất cả chunk đã
--     được tạo cho một bài (kiểm tra qua flag thủ công từ ứng dụng)
-- LÝ DO: Sau khi background job tạo xong toàn bộ chunk + embed,
-- đánh dấu bài gốc là đã xử lý để pipeline không xử lý lại.
CREATE OR REPLACE FUNCTION fn_TinTuc_DanhDauXuLy()
RETURNS TRIGGER AS $$
BEGIN
    UPDATE TinTucViMo
       SET DaXuLy  = TRUE,
           NgayXuLy = NOW()
     WHERE TinTucID = NEW.TinTucID
       AND DaXuLy   = FALSE;
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER TRG_TinTuc_DanhDauXuLy
    AFTER INSERT ON TinTuc_Chunk
    FOR EACH ROW EXECUTE FUNCTION fn_TinTuc_DanhDauXuLy();


-- ============================================================
-- ── PHẦN 5: STORED FUNCTIONS ────────────────────────────────
-- ============================================================

-- ── Core functions (từ v4) ───────────────────────────────────

-- 1. Dashboard tổng quan tháng
CREATE OR REPLACE FUNCTION sp_Dashboard(
    p_UID INT, p_Thang SMALLINT, p_Nam SMALLINT
) RETURNS TABLE (
    TongThu    NUMERIC, TongChi   NUMERIC,
    ThangDu    NUMERIC, TongSoDu  NUMERIC,
    TongTaiSan NUMERIC, TongNo    NUMERIC,
    TongChoVay NUMERIC
) AS $$
BEGIN
    RETURN QUERY
    SELECT
        COALESCE(SUM(CASE WHEN LoaiGiaoDich='Thu' THEN SoTien ELSE 0 END),0),
        COALESCE(SUM(CASE WHEN LoaiGiaoDich='Chi' THEN SoTien ELSE 0 END),0),
        COALESCE(SUM(CASE WHEN LoaiGiaoDich='Thu'  THEN  SoTien
                          WHEN LoaiGiaoDich='Chi'  THEN -SoTien ELSE 0 END),0),
        (SELECT COALESCE(SUM(SoDu),0) FROM TaiKhoan
         WHERE NguoiDungID=p_UID AND TrangThai=TRUE AND TinhVaoTongTai=TRUE),
        (SELECT COALESCE(SUM(SoDu),0) FROM TaiKhoan
         WHERE NguoiDungID=p_UID AND TrangThai=TRUE),
        (SELECT COALESCE(SUM(SoTienGoc-SoTienDaTra),0) FROM No_VayMuon
         WHERE NguoiDungID=p_UID AND LoaiNo='ToiVay'
           AND TrangThai IN ('ChuaTra','DangTra')),
        (SELECT COALESCE(SUM(SoTienGoc-SoTienDaTra),0) FROM No_VayMuon
         WHERE NguoiDungID=p_UID AND LoaiNo='ToiChoVay'
           AND TrangThai IN ('ChuaTra','DangTra'))
    FROM GiaoDich
    WHERE NguoiDungID=p_UID
      AND EXTRACT(MONTH FROM NgayGiaoDich)=p_Thang
      AND EXTRACT(YEAR  FROM NgayGiaoDich)=p_Nam;
END;
$$ LANGUAGE plpgsql;

-- 2. Thống kê thu chi theo danh mục
CREATE OR REPLACE FUNCTION sp_ThongKeThuChi(
    p_UID INT, p_Thang SMALLINT, p_Nam SMALLINT
) RETURNS TABLE (
    LoaiGiaoDich VARCHAR, TenDanhMuc    VARCHAR,
    TenDanhMucCha VARCHAR, SoLuong     BIGINT,
    TongSoTien   NUMERIC,  PhanTram    NUMERIC
) AS $$
BEGIN
    RETURN QUERY
    WITH tong AS (
        SELECT COALESCE(SUM(SoTien),0) AS T FROM GiaoDich
        WHERE NguoiDungID=p_UID
          AND EXTRACT(MONTH FROM NgayGiaoDich)=p_Thang
          AND EXTRACT(YEAR  FROM NgayGiaoDich)=p_Nam
    )
    SELECT g.LoaiGiaoDich, d.TenDanhMuc,
           dc.TenDanhMuc AS TenDanhMucCha,
           COUNT(g.GiaoDichID),
           SUM(g.SoTien),
           ROUND(SUM(g.SoTien)*100.0/NULLIF(t.T,0),1)
    FROM GiaoDich g
    JOIN DanhMuc d  ON g.DanhMucID    = d.DanhMucID
    LEFT JOIN DanhMuc dc ON d.DanhMucChaID = dc.DanhMucID, tong t
    WHERE g.NguoiDungID=p_UID
      AND EXTRACT(MONTH FROM g.NgayGiaoDich)=p_Thang
      AND EXTRACT(YEAR  FROM g.NgayGiaoDich)=p_Nam
    GROUP BY g.LoaiGiaoDich, d.TenDanhMuc, dc.TenDanhMuc, t.T
    ORDER BY g.LoaiGiaoDich, SUM(g.SoTien) DESC;
END;
$$ LANGUAGE plpgsql;

-- 3. So sánh chi tiêu 2 tháng
CREATE OR REPLACE FUNCTION sp_SoSanhThang(
    p_UID INT,
    p_ThangHT SMALLINT, p_NamHT SMALLINT,
    p_ThangTC SMALLINT, p_NamTC SMALLINT
) RETURNS TABLE (
    TenDanhMuc VARCHAR, ThangHienTai NUMERIC,
    ThangTruoc NUMERIC, ChenhLech    NUMERIC,
    PhanTramThayDoi NUMERIC
) AS $$
BEGIN
    RETURN QUERY
    SELECT d.TenDanhMuc,
        COALESCE(SUM(CASE WHEN EXTRACT(MONTH FROM g.NgayGiaoDich)=p_ThangHT
                          AND  EXTRACT(YEAR  FROM g.NgayGiaoDich)=p_NamHT
                     THEN g.SoTien END),0),
        COALESCE(SUM(CASE WHEN EXTRACT(MONTH FROM g.NgayGiaoDich)=p_ThangTC
                          AND  EXTRACT(YEAR  FROM g.NgayGiaoDich)=p_NamTC
                     THEN g.SoTien END),0),
        COALESCE(SUM(CASE WHEN EXTRACT(MONTH FROM g.NgayGiaoDich)=p_ThangHT
                          AND  EXTRACT(YEAR  FROM g.NgayGiaoDich)=p_NamHT
                     THEN g.SoTien END),0) -
        COALESCE(SUM(CASE WHEN EXTRACT(MONTH FROM g.NgayGiaoDich)=p_ThangTC
                          AND  EXTRACT(YEAR  FROM g.NgayGiaoDich)=p_NamTC
                     THEN g.SoTien END),0),
        ROUND((COALESCE(SUM(CASE WHEN EXTRACT(MONTH FROM g.NgayGiaoDich)=p_ThangHT
                                 AND  EXTRACT(YEAR  FROM g.NgayGiaoDich)=p_NamHT
                            THEN g.SoTien END),0) -
               COALESCE(SUM(CASE WHEN EXTRACT(MONTH FROM g.NgayGiaoDich)=p_ThangTC
                                 AND  EXTRACT(YEAR  FROM g.NgayGiaoDich)=p_NamTC
                            THEN g.SoTien END),0)) * 100.0
            / NULLIF(SUM(CASE WHEN EXTRACT(MONTH FROM g.NgayGiaoDich)=p_ThangTC
                              AND  EXTRACT(YEAR  FROM g.NgayGiaoDich)=p_NamTC
                         THEN g.SoTien END),0), 1)
    FROM GiaoDich g
    JOIN DanhMuc d ON g.DanhMucID=d.DanhMucID
    WHERE g.NguoiDungID=p_UID AND g.LoaiGiaoDich='Chi'
    GROUP BY d.TenDanhMuc
    ORDER BY COALESCE(SUM(CASE WHEN EXTRACT(MONTH FROM g.NgayGiaoDich)=p_ThangHT
                               AND  EXTRACT(YEAR  FROM g.NgayGiaoDich)=p_NamHT
                          THEN g.SoTien END),0) DESC;
END;
$$ LANGUAGE plpgsql;

-- 4. sp_DonDepDuLieuAI — Dọn dẹp dữ liệu cũ
-- LÝ DO: Gọi bởi Hangfire job lúc 2:00 AM hàng ngày.
-- Xóa bài báo + cascade chunk cũ hơn 90 ngày, expire cache.
CREATE OR REPLACE FUNCTION sp_DonDepDuLieuAI(
    p_GiuLaiNgay    INT DEFAULT 90
)
RETURNS JSONB AS $$
DECLARE
    v_SoTinXoa          INT;
    v_SoKhuyenNghiXoa   INT;
BEGIN
    -- Đánh dấu hết hạn KhuyenNghiAI đã qua giờ
    UPDATE KhuyenNghiAI
    SET    TrangThai = 'Expired'
    WHERE  TrangThai  = 'Active'
      AND  NgayHetHan < NOW();
    GET DIAGNOSTICS v_SoKhuyenNghiXoa = ROW_COUNT;

    -- Xóa bài báo cũ (CASCADE sẽ xóa chunk tự động)
    DELETE FROM TinTucViMo
    WHERE NgayXuatBan < NOW() - make_interval(days => p_GiuLaiNgay);
    GET DIAGNOSTICS v_SoTinXoa = ROW_COUNT;

    RETURN jsonb_build_object(
        'tinXoa',           v_SoTinXoa,
        'khuyenNghiHetHan', v_SoKhuyenNghiXoa,
        'thoiDiem',         NOW()
    );
END;
$$ LANGUAGE plpgsql;

-- ── AI MODULE v5 functions ───────────────────────────────────

-- 5. fn_TimChunkLienQuan — Tìm top-K chunk liên quan (RAG Retrieval)
-- Đây là API chính để tầng Service gọi khi làm RAG retrieval.
-- Tham số:
--   p_query_vector  → Vector đã embed từ câu hỏi/hồ sơ user
--   p_so_ngay       → Chỉ xét tin trong N ngày gần nhất
--   p_top_k         → Số chunk cần lấy
-- Trả về: ChunkID, nội dung, nguồn, độ tin cậy, similarity score
CREATE OR REPLACE FUNCTION fn_TimChunkLienQuan(
    p_query_vector  vector(768),
    p_so_ngay       INT DEFAULT 7,
    p_top_k         INT DEFAULT 5
)
RETURNS TABLE (
    ChunkID         INT,
    NoiDungChunk    TEXT,
    TieuDe          VARCHAR(500),
    TenNguon        VARCHAR(100),
    DoTinCay        SMALLINT,
    NgayXuatBan     TIMESTAMP,
    DiemTuongDong   NUMERIC         -- 1.0 = giống hoàn hảo, 0 = khác hẳn
) AS $$
BEGIN
    RETURN QUERY
    SELECT
        c.ChunkID,
        c.NoiDungChunk,
        t.TieuDe,
        n.TenNguon,
        n.DoTinCay,
        t.NgayXuatBan,
        (1 - (c.Embedding <=> p_query_vector))::NUMERIC AS DiemTuongDong
    FROM TinTuc_Chunk c
    INNER JOIN TinTucViMo t ON t.TinTucID    = c.TinTucID
    INNER JOIN NguonTin   n ON n.NguonTinID  = t.NguonTinID
    WHERE t.NgayXuatBan >= NOW() - (p_so_ngay || ' days')::INTERVAL
      AND n.KichHoat = TRUE
    ORDER BY c.Embedding <=> p_query_vector ASC,  -- cosine distance nhỏ = giống
             n.DoTinCay DESC                       -- ưu tiên nguồn tin cậy
    LIMIT p_top_k;
END;
$$ LANGUAGE plpgsql STABLE;

COMMENT ON FUNCTION fn_TimChunkLienQuan IS
    'RAG Retrieval: tìm top-K chunk liên quan nhất, kết hợp semantic + độ tin cậy nguồn';

-- 6. fn_LayKhuyenNghiActive — Lấy khuyến nghị AI hiện hành cho user
-- Trả về NULL nếu không có cache hợp lệ → Service cần gọi LLM mới.
-- Đồng thời tăng SoLanXem.
CREATE OR REPLACE FUNCTION fn_LayKhuyenNghiActive(
    p_nguoi_dung_id     INT,
    p_loai              VARCHAR(30) DEFAULT 'CoVanViMo'
)
RETURNS TABLE (
    KhuyenNghiID    INT,
    TomTatNgan      VARCHAR(500),
    KichBanJSON     JSONB,
    NhietKeTT       VARCHAR(15),
    DiemRuiRo       SMALLINT,
    NgayTao         TIMESTAMP
) AS $$
DECLARE
    v_id INT;
BEGIN
    SELECT k.KhuyenNghiID INTO v_id
      FROM KhuyenNghiAI k
     WHERE k.NguoiDungID    = p_nguoi_dung_id
       AND k.LoaiKhuyenNghi = p_loai
       AND k.TrangThai      = 'Active'
       AND k.NgayHetHan     > NOW()
     ORDER BY k.NgayTao DESC
     LIMIT 1;

    IF v_id IS NULL THEN
        RETURN;                    -- cache miss
    END IF;

    -- Tăng view count
    UPDATE KhuyenNghiAI
       SET SoLanXem = SoLanXem + 1
     WHERE KhuyenNghiAI.KhuyenNghiID = v_id;

    RETURN QUERY
    SELECT k.KhuyenNghiID, k.TomTatNgan, k.KichBanJSON,
           k.NhietKeTT, k.DiemRuiRo, k.NgayTao
      FROM KhuyenNghiAI k
     WHERE k.KhuyenNghiID = v_id;
END;
$$ LANGUAGE plpgsql;

-- 7. fn_DonDepCacheAI — Housekeeping chi tiết module AI
-- Gọi từ cronjob hoặc Hangfire mỗi ngày.
CREATE OR REPLACE FUNCTION fn_DonDepCacheAI()
RETURNS TABLE (
    SoKhuyenNghiHetHan  INT,
    SoBaiBaoCu          INT,
    SoChunkXoa          INT
) AS $$
DECLARE
    v_knh INT; v_baibao INT; v_chunk INT;
BEGIN
    -- Expire các khuyến nghị quá hạn
    WITH updated AS (
        UPDATE KhuyenNghiAI
           SET TrangThai = 'Expired'
         WHERE TrangThai  = 'Active'
           AND NgayHetHan < NOW()
        RETURNING 1
    )
    SELECT COUNT(*) INTO v_knh FROM updated;

    -- Đếm số chunk sẽ bị xóa
    SELECT COUNT(*) INTO v_chunk
      FROM TinTuc_Chunk c
      JOIN TinTucViMo  t ON t.TinTucID = c.TinTucID
     WHERE t.NgayXuatBan < NOW() - INTERVAL '90 days';

    -- Xóa bài báo cũ (CASCADE sẽ xóa chunk tự động)
    WITH deleted AS (
        DELETE FROM TinTucViMo
         WHERE NgayXuatBan < NOW() - INTERVAL '90 days'
        RETURNING 1
    )
    SELECT COUNT(*) INTO v_baibao FROM deleted;

    RETURN QUERY SELECT v_knh, v_baibao, v_chunk;
END;
$$ LANGUAGE plpgsql;

-- 8. fn_LayDuLieuRAG — Tổng hợp dữ liệu cho AI Prompt (kết hợp v4+v5)
-- LÝ DO: Trái tim của "Bước 2 - Não bộ suy luận" trong pipeline RAG.
-- Gọi từ IAiAdvisorService trong .NET để lấy toàn bộ dữ liệu
-- (vĩ mô + cá nhân) dưới dạng JSONB, đưa thẳng vào Prompt.
-- Tham số:
--   p_NguoiDungID   → ID người dùng cần phân tích
--   p_query_vector  → Vector embed từ câu hỏi (dùng RAG chunking)
--   p_so_ngay       → Số ngày lấy tin (mặc định 7)
--   p_top_k         → Số chunk lấy (mặc định 8)
CREATE OR REPLACE FUNCTION fn_LayDuLieuRAG(
    p_NguoiDungID   INT,
    p_query_vector  vector(768)     DEFAULT NULL,
    p_so_ngay       INT             DEFAULT 7,
    p_top_k         INT             DEFAULT 8
)
RETURNS JSONB AS $$
DECLARE
    v_CaNhan JSONB;
    v_ViMo   JSONB;
BEGIN
    -- ── Dữ liệu tài chính cá nhân ───────────────────────────
    SELECT jsonb_build_object(
        'taiSanRong',       COALESCE(tsr.TaiSanRong,  0),
        'tongTaiSan',       COALESCE(tsr.TongTaiSan,  0),
        'tongNo',           COALESCE(tsr.TongNo,      0),

        'danhSachTaiKhoan', (
            SELECT COALESCE(jsonb_agg(jsonb_build_object(
                'ten',  tk.TenTaiKhoan,
                'loai', tk.LoaiTaiKhoan,
                'soDu', tk.SoDu
            ) ORDER BY tk.SoDu DESC), '[]'::jsonb)
            FROM TaiKhoan tk
            WHERE tk.NguoiDungID = p_NguoiDungID
              AND tk.TrangThai = TRUE AND tk.TinhVaoTongTai = TRUE
        ),

        'thuThang',  COALESCE((
            SELECT SUM(SoTien) FROM GiaoDich
            WHERE NguoiDungID = p_NguoiDungID AND LoaiGiaoDich = 'Thu'
              AND EXTRACT(MONTH FROM NgayGiaoDich) = EXTRACT(MONTH FROM CURRENT_DATE)
              AND EXTRACT(YEAR  FROM NgayGiaoDich) = EXTRACT(YEAR  FROM CURRENT_DATE)
        ), 0),
        'chiThang',  COALESCE((
            SELECT SUM(SoTien) FROM GiaoDich
            WHERE NguoiDungID = p_NguoiDungID AND LoaiGiaoDich = 'Chi'
              AND EXTRACT(MONTH FROM NgayGiaoDich) = EXTRACT(MONTH FROM CURRENT_DATE)
              AND EXTRACT(YEAR  FROM NgayGiaoDich) = EXTRACT(YEAR  FROM CURRENT_DATE)
        ), 0),

        'nganSachNguyHiem', (
            SELECT COALESCE(jsonb_agg(jsonb_build_object(
                'danhMuc',   vns.TenDanhMuc,
                'giaoHan',   vns.SoTienGioiHan,
                'daChiTieu', vns.SoTienDaChiTieu,
                'phanTram',  vns.PhanTramSuDung,
                'trangThai', vns.TrangThai
            )), '[]'::jsonb)
            FROM vw_NganSach vns
            WHERE vns.NguoiDungID = p_NguoiDungID
              AND vns.Thang = EXTRACT(MONTH FROM CURRENT_DATE)
              AND vns.Nam   = EXTRACT(YEAR  FROM CURRENT_DATE)
              AND vns.TrangThai IN ('SapVuot','VuotNganSach')
        ),

        'noDangTra', (
            SELECT COALESCE(jsonb_agg(jsonb_build_object(
                'tenDoiTac', vn.TenDoiTac,
                'loaiNo',    vn.LoaiNo,
                'conLai',    vn.ConLai,
                'laiSuat',   vn.LaiSuat,
                'ngayDaoHan',vn.NgayDaoHan,
                'isQuaHan',  vn.IsQuaHan
            )), '[]'::jsonb)
            FROM vw_No vn
            WHERE vn.NguoiDungID = p_NguoiDungID
              AND vn.TrangThai IN ('ChuaTra','DangTra')
        ),

        'mucTieuHienTai', (
            SELECT COALESCE(jsonb_agg(jsonb_build_object(
                'ten',         vmt.TenMucTieu,
                'loai',        vmt.LoaiMucTieu,
                'phanTram',    vmt.PhanTramHoanThanh,
                'soNgayCon',   vmt.SoNgayCon,
                'canTietKiem', vmt.CanTietKiemMoiThang
            )), '[]'::jsonb)
            FROM vw_MucTieu vmt
            WHERE vmt.NguoiDungID = p_NguoiDungID
              AND vmt.TrangThai = 'DangThucHien'
            LIMIT 5
        )
    )
    INTO v_CaNhan
    FROM (SELECT * FROM vw_TaiSanRong WHERE NguoiDungID = p_NguoiDungID) tsr;

    -- ── Tin tức vĩ mô (RAG v5 chunks) ────────────────────────
    IF p_query_vector IS NOT NULL THEN
        -- Dùng semantic search qua TinTuc_Chunk
        SELECT jsonb_build_object(
            'ngayLayDuLieu', NOW(),
            'phuongPhap',    'RAG_Chunk_Semantic',
            'danhSachChunk', (
                SELECT COALESCE(jsonb_agg(jsonb_build_object(
                    'chunkID',    r.ChunkID,
                    'tieuDe',     r.TieuDe,
                    'noiDung',    r.NoiDungChunk,
                    'nguon',      r.TenNguon,
                    'doTinCay',   r.DoTinCay,
                    'ngay',       r.NgayXuatBan,
                    'tuongDong',  r.DiemTuongDong
                )), '[]'::jsonb)
                FROM fn_TimChunkLienQuan(p_query_vector, p_so_ngay, p_top_k) r
            )
        )
        INTO v_ViMo;
    ELSE
        -- Fallback: lấy tin tức mới nhất (tương thích với v4)
        SELECT jsonb_build_object(
            'ngayLayDuLieu', NOW(),
            'phuongPhap',    'Fallback_MoiNhat',
            'danhSachTin', (
                SELECT COALESCE(jsonb_agg(jsonb_build_object(
                    'tieuDe',   t.TieuDe,
                    'phanLoai', t.PhanLoai,
                    'tomTat',   t.TomTatAI,
                    'mucDo',    t.MucDoTacDong,
                    'ngay',     t.NgayXuatBan,
                    'nguon',    n.TenNguon
                ) ORDER BY t.NgayXuatBan DESC), '[]'::jsonb)
                FROM TinTucViMo t
                JOIN NguonTin   n ON n.NguonTinID = t.NguonTinID
                WHERE t.DaXuLy = TRUE AND n.KichHoat = TRUE
                  AND t.NgayXuatBan >= NOW() - (p_so_ngay || ' days')::INTERVAL
                ORDER BY
                    CASE t.MucDoTacDong WHEN 'RatCao' THEN 1 WHEN 'Cao' THEN 2
                        WHEN 'TrungBinh' THEN 3 ELSE 4 END,
                    t.NgayXuatBan DESC
                LIMIT p_top_k
            )
        )
        INTO v_ViMo;
    END IF;

    RETURN jsonb_build_object(
        'nguoiDungID', p_NguoiDungID,
        'thoiDiem',    NOW(),
        'viMo',        v_ViMo,
        'caNhan',      v_CaNhan
    );
END;
$$ LANGUAGE plpgsql;

COMMENT ON FUNCTION fn_LayDuLieuRAG(INT, vector, INT, INT) IS
    'Tổng hợp dữ liệu RAG v5 (semantic chunks + cá nhân) → JSONB đưa vào AI Prompt.
     Nếu p_query_vector = NULL thì fallback lấy tin mới nhất (tương thích v4).
     Gọi từ IAiAdvisorService trong ASP.NET Core.';


-- ============================================================
-- ── PHẦN 6: VIEWS ───────────────────────────────────────────
-- ============================================================

-- ── Core views (từ v4) ──────────────────────────────────────

-- 1. Chi tiết giao dịch đầy đủ (kèm tên danh mục, tài khoản, nhãn)
CREATE OR REPLACE VIEW vw_GiaoDichChiTiet AS
SELECT
    g.GiaoDichID, g.NguoiDungID, nd.HoTen,
    g.LoaiGiaoDich, g.SoTien,
    g.NgayGiaoDich, g.GioGiaoDich, g.MoTa,
    g.HinhThucThanhToan, g.NguonDuLieu, g.ViTri,
    d.TenDanhMuc, dc.TenDanhMuc AS TenDanhMucCha,
    tk.TenTaiKhoan, tk.LoaiTaiKhoan,
    tkn.TenTaiKhoan AS TenTaiKhoanNhan,
    STRING_AGG(nt.TenNhanTu, ', ' ORDER BY nt.TenNhanTu) AS DanhSachNhanTu,
    g.NgayTao, g.NgayCapNhat
FROM GiaoDich g
JOIN NguoiDung nd    ON g.NguoiDungID    = nd.NguoiDungID
JOIN DanhMuc   d     ON g.DanhMucID      = d.DanhMucID
LEFT JOIN DanhMuc dc ON d.DanhMucChaID   = dc.DanhMucID
JOIN TaiKhoan  tk    ON g.TaiKhoanID     = tk.TaiKhoanID
LEFT JOIN TaiKhoan tkn ON g.TaiKhoanNhanID = tkn.TaiKhoanID
LEFT JOIN GiaoDich_NhanTu gnt ON g.GiaoDichID = gnt.GiaoDichID
LEFT JOIN NhanTu nt  ON gnt.NhanTuID     = nt.NhanTuID
GROUP BY g.GiaoDichID, nd.HoTen, d.TenDanhMuc, dc.TenDanhMuc,
         tk.TenTaiKhoan, tk.LoaiTaiKhoan, tkn.TenTaiKhoan;

-- 2. Tình trạng ngân sách
CREATE OR REPLACE VIEW vw_NganSach AS
SELECT
    n.NganSachID, n.NguoiDungID, d.TenDanhMuc,
    n.Thang, n.Nam,
    n.SoTienGioiHan, n.SoTienDaChiTieu,
    n.SoTienGioiHan - n.SoTienDaChiTieu AS SoTienConLai,
    CAST(n.SoTienDaChiTieu * 100.0 / NULLIF(n.SoTienGioiHan,0) AS NUMERIC(5,1)) AS PhanTramSuDung,
    CASE
        WHEN n.SoTienDaChiTieu >= n.SoTienGioiHan       THEN 'VuotNganSach'
        WHEN n.SoTienDaChiTieu >= n.SoTienGioiHan * 0.8 THEN 'SapVuot'
        ELSE 'BinhThuong'
    END AS TrangThai
FROM NganSach n
JOIN DanhMuc d ON n.DanhMucID = d.DanhMucID;

-- 3. Tình trạng mục tiêu
CREATE OR REPLACE VIEW vw_MucTieu AS
SELECT
    m.MucTieuID, m.NguoiDungID, m.TenMucTieu,
    m.LoaiMucTieu, m.Icon, m.MauSac,
    m.SoTienMucTieu, m.SoTienHienTai,
    m.SoTienMucTieu - m.SoTienHienTai AS ConThieu,
    CAST(m.SoTienHienTai * 100.0 / NULLIF(m.SoTienMucTieu,0) AS NUMERIC(5,1)) AS PhanTramHoanThanh,
    m.NgayMucTieu,
    CASE WHEN m.NgayMucTieu IS NOT NULL
         THEN m.NgayMucTieu - CURRENT_DATE END AS SoNgayCon,
    CASE WHEN m.NgayMucTieu IS NOT NULL AND m.NgayMucTieu > CURRENT_DATE
         THEN ROUND((m.SoTienMucTieu - m.SoTienHienTai)::NUMERIC
              / GREATEST(1, EXTRACT(YEAR  FROM AGE(m.NgayMucTieu)) * 12
                          + EXTRACT(MONTH FROM AGE(m.NgayMucTieu))))
    END AS CanTietKiemMoiThang,
    m.TrangThai, m.NgayHoanThanh
FROM MucTieu m;

-- 4. Tình trạng nợ
CREATE OR REPLACE VIEW vw_No AS
SELECT
    n.NoID, n.NguoiDungID,
    n.LoaiNo, n.TenDoiTac, n.SoDienThoai,
    n.SoTienGoc, n.SoTienDaTra,
    n.SoTienGoc - n.SoTienDaTra AS ConLai,
    CAST(n.SoTienDaTra * 100.0 / NULLIF(n.SoTienGoc,0) AS NUMERIC(5,1)) AS PhanTramDaTra,
    n.LaiSuat, n.NgayVay, n.NgayDaoHan,
    CASE WHEN n.NgayDaoHan IS NOT NULL AND n.NgayDaoHan < CURRENT_DATE
              AND n.TrangThai IN ('ChuaTra','DangTra') THEN TRUE
         ELSE FALSE END AS IsQuaHan,
    n.MoTa, n.TrangThai
FROM No_VayMuon n;

-- 5. Dòng tiền tích lũy theo ngày (cho biểu đồ đường)
CREATE OR REPLACE VIEW vw_DongTienTichLuy AS
SELECT
    g.NguoiDungID, g.NgayGiaoDich,
    EXTRACT(MONTH FROM g.NgayGiaoDich) AS Thang,
    EXTRACT(YEAR  FROM g.NgayGiaoDich) AS Nam,
    SUM(CASE WHEN g.LoaiGiaoDich='Thu' THEN  g.SoTien
             WHEN g.LoaiGiaoDich='Chi' THEN -g.SoTien
             ELSE 0 END) AS DongTienNgay,
    SUM(SUM(CASE WHEN g.LoaiGiaoDich='Thu' THEN  g.SoTien
                 WHEN g.LoaiGiaoDich='Chi' THEN -g.SoTien
                 ELSE 0 END))
        OVER (PARTITION BY g.NguoiDungID,
                           EXTRACT(YEAR  FROM g.NgayGiaoDich),
                           EXTRACT(MONTH FROM g.NgayGiaoDich)
              ORDER BY g.NgayGiaoDich
              ROWS UNBOUNDED PRECEDING) AS TichLuy
FROM GiaoDich g
GROUP BY g.NguoiDungID, g.NgayGiaoDich;

-- 6. Tài sản ròng (Net Worth)
CREATE OR REPLACE VIEW vw_TaiSanRong AS
SELECT
    tk.NguoiDungID,
    SUM(CASE WHEN tk.TinhVaoTongTai THEN tk.SoDu ELSE 0 END) AS TongTaiSan,
    COALESCE((SELECT SUM(SoTienGoc - SoTienDaTra) FROM No_VayMuon
              WHERE NguoiDungID = tk.NguoiDungID AND LoaiNo = 'ToiVay'
                AND TrangThai IN ('ChuaTra','DangTra')), 0) AS TongNo,
    SUM(CASE WHEN tk.TinhVaoTongTai THEN tk.SoDu ELSE 0 END)
    - COALESCE((SELECT SUM(SoTienGoc - SoTienDaTra) FROM No_VayMuon
                WHERE NguoiDungID = tk.NguoiDungID AND LoaiNo = 'ToiVay'
                  AND TrangThai IN ('ChuaTra','DangTra')), 0) AS TaiSanRong
FROM TaiKhoan tk
WHERE tk.TrangThai = TRUE
GROUP BY tk.NguoiDungID;

-- 7. Cơ cấu tài sản theo loại — dữ liệu cho Doughnut Chart
CREATE OR REPLACE VIEW vw_CoCauTaiSan AS
SELECT
    tk.NguoiDungID,
    tk.LoaiTaiKhoan,
    SUM(tk.SoDu)                                    AS TongSoDu,
    COUNT(*)                                        AS SoTaiKhoan,
    ROUND(
        SUM(tk.SoDu) * 100.0
        / NULLIF(SUM(SUM(tk.SoDu)) OVER (PARTITION BY tk.NguoiDungID), 0),
        1
    )                                               AS TyTrongPhanTram,
    CASE tk.LoaiTaiKhoan
        WHEN 'TienMat'    THEN 'AnToan'
        WHEN 'TietKiem'   THEN 'AnToan'
        WHEN 'NganHang'   THEN 'AnToan'
        WHEN 'ViDienTu'   THEN 'AnToan'
        WHEN 'TheTinDung' THEN 'No'
        ELSE                   'Khac'
    END                                             AS NhomRuiRo
FROM TaiKhoan tk
WHERE tk.TrangThai = TRUE AND tk.TinhVaoTongTai = TRUE
GROUP BY tk.NguoiDungID, tk.LoaiTaiKhoan;

-- ── AI MODULE v5 views ───────────────────────────────────────

-- 8. Tóm tắt tin tức theo chủ đề trong 7 ngày gần nhất
-- Dùng cho "Nhiệt kế thị trường" trên dashboard.
CREATE OR REPLACE VIEW vw_TomTatViMo_7Ngay AS
SELECT
    t.PhanLoai,
    COUNT(*)                              AS SoTin,
    ROUND(AVG(t.DiemCamXuc)::NUMERIC, 2)  AS DiemCamXucTB,
    COUNT(*) FILTER (WHERE t.MucDoTacDong IN ('Cao','RatCao')) AS SoTinTacDongCao,
    MAX(t.NgayXuatBan)                    AS TinMoiNhat
FROM TinTucViMo t
INNER JOIN NguonTin n ON n.NguonTinID = t.NguonTinID
WHERE t.NgayXuatBan >= NOW() - INTERVAL '7 days'
  AND n.KichHoat = TRUE
GROUP BY t.PhanLoai
ORDER BY SoTinTacDongCao DESC, SoTin DESC;

COMMENT ON VIEW vw_TomTatViMo_7Ngay IS
    'Dashboard: thống kê số tin + cảm xúc trung bình theo chủ đề trong 7 ngày';

-- 9. Khuyến nghị AI còn hiệu lực của từng user
CREATE OR REPLACE VIEW vw_KhuyenNghiHienTai AS
SELECT DISTINCT ON (ka.NguoiDungID, ka.LoaiKhuyenNghi)
    ka.KhuyenNghiID,
    ka.NguoiDungID,
    nd.HoTen,
    ka.LoaiKhuyenNghi,
    ka.DiemRuiRo,
    ka.NhietKeTT,
    ka.TomTatNgan,
    ka.KichBanJSON,
    ka.NgayHetHan,
    ka.SoLanXem,
    ka.PhanHoiNguoiDung,
    ka.NgayTao,
    ROUND(EXTRACT(EPOCH FROM (ka.NgayHetHan - NOW())) / 60) AS PhutConLai
FROM KhuyenNghiAI ka
JOIN NguoiDung nd ON ka.NguoiDungID = nd.NguoiDungID
WHERE ka.TrangThai = 'Active'
  AND ka.NgayHetHan > NOW()
ORDER BY ka.NguoiDungID, ka.LoaiKhuyenNghi, ka.NgayTao DESC;

-- 10. Thống kê hiệu quả module AI (cho admin)
-- Theo dõi chi phí, feedback và tỷ lệ hài lòng.
CREATE OR REPLACE VIEW vw_ThongKe_ModuleAI AS
SELECT
    DATE(NgayTao)                         AS Ngay,
    LoaiKhuyenNghi,
    MoHinhLLM,
    COUNT(*)                              AS SoLanGoi,
    SUM(SoTokenDung)                      AS TongToken,
    ROUND(AVG(ThoiGianXuLyMs)::NUMERIC, 0) AS ThoiGianTBMs,
    COUNT(*) FILTER (WHERE PhanHoiNguoiDung = 1)  AS SoLuotThich,
    COUNT(*) FILTER (WHERE PhanHoiNguoiDung = -1) AS SoLuotKhongThich,
    ROUND(
        100.0 * COUNT(*) FILTER (WHERE PhanHoiNguoiDung = 1)
              / NULLIF(COUNT(*) FILTER (WHERE PhanHoiNguoiDung <> 0), 0),
        1
    ) AS TyLeHaiLong
FROM KhuyenNghiAI
WHERE NgayTao >= NOW() - INTERVAL '30 days'
GROUP BY DATE(NgayTao), LoaiKhuyenNghi, MoHinhLLM
ORDER BY Ngay DESC, SoLanGoi DESC;

COMMENT ON VIEW vw_ThongKe_ModuleAI IS
    'Admin dashboard: theo dõi chi phí LLM & mức độ hài lòng 30 ngày';

-- 11. Tin tức vĩ mô mới nhất đã lọc — sidebar dashboard
CREATE OR REPLACE VIEW vw_TinTucMoiNhat AS
SELECT
    t.TinTucID,
    t.TieuDe,
    t.PhanLoai,
    t.TomTatAI                            AS TomTatSach,
    t.DiemCamXuc,
    t.MucDoTacDong,
    n.TenNguon,
    n.DoTinCay,
    t.URL,
    t.NgayXuatBan,
    CASE
        WHEN t.DiemCamXuc >=  4 THEN 'ThamLam'
        WHEN t.DiemCamXuc >=  1 THEN 'LacQuan'
        WHEN t.DiemCamXuc  =  0 THEN 'TrungTinh'
        WHEN t.DiemCamXuc >= -3 THEN 'ThanTrong'
        ELSE                         'SoHai'
    END AS NhanNhietKe
FROM TinTucViMo t
JOIN NguonTin n ON n.NguonTinID = t.NguonTinID
WHERE t.DaXuLy = TRUE
  AND t.NgayXuatBan >= NOW() - INTERVAL '48 hours'
  AND n.KichHoat = TRUE
ORDER BY
    CASE t.MucDoTacDong
        WHEN 'RatCao' THEN 1 WHEN 'Cao' THEN 2
        WHEN 'TrungBinh' THEN 3 ELSE 4
    END,
    t.NgayXuatBan DESC;


-- ============================================================
-- THÔNG BÁO KẾT THÚC
-- ============================================================
DO $$ BEGIN
    RAISE NOTICE '╔══════════════════════════════════════════════════════════╗';
    RAISE NOTICE '║  QLTC v4+v5 MERGED — Tạo CSDL thành công!              ║';
    RAISE NOTICE '╠══════════════════════════════════════════════════════════╣';
    RAISE NOTICE '║  22 bảng  │ 11 triggers │ 8 functions │ 11 views        ║';
    RAISE NOTICE '║  30 indexes (gồm 1 HNSW pgvector cho RAG)               ║';
    RAISE NOTICE '╠══════════════════════════════════════════════════════════╣';
    RAISE NOTICE '║  CORE MODULE (bảng 1-18) — từ v4:                       ║';
    RAISE NOTICE '║  • NguoiDung, TaiKhoan, GiaoDich, NganSach...           ║';
    RAISE NOTICE '║  • 9 core views, 7 core functions                       ║';
    RAISE NOTICE '╠══════════════════════════════════════════════════════════╣';
    RAISE NOTICE '║  AI MODULE v5 (bảng 19-22) — RAG chuẩn:                 ║';
    RAISE NOTICE '║  • NguonTin     — Quản lý nguồn tin có độ tin cậy       ║';
    RAISE NOTICE '║  • TinTucViMo   — Metadata bài viết (RAG Bước 1)        ║';
    RAISE NOTICE '║  • TinTuc_Chunk — Vector 768D HNSW (RAG Bước 2) ★       ║';
    RAISE NOTICE '║  • KhuyenNghiAI — Cache + audit trail (RAG Bước 3)      ║';
    RAISE NOTICE '║  • fn_TimChunkLienQuan  — Semantic retrieval             ║';
    RAISE NOTICE '║  • fn_LayDuLieuRAG      — Tổng hợp prompt cho .NET      ║';
    RAISE NOTICE '╠══════════════════════════════════════════════════════════╣';
    RAISE NOTICE '║  YÊU CẦU: PostgreSQL 16 + pgvector đã được cài           ║';
    RAISE NOTICE '║  Ubuntu: apt install postgresql-16-pgvector               ║';
    RAISE NOTICE '╚══════════════════════════════════════════════════════════╝';
END $$;
