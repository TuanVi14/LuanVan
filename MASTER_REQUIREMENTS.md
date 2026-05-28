# MASTER_REQUIREMENTS.md — Hệ thống Quản lý Tài chính Cá nhân (QLTC)

> **File này kết hợp 3 nguồn:** code-level detail (REQUIREMENTS.md) + granularity DB/infra (PROJECT_CHECKLIST) + trọng số/Definition of Done (FUNC_REQUIREMENTS). Đây là file duy nhất AI agent cần đọc.

---

## 0. HƯỚNG DẪN CHO AI AGENT (Codex / Claude Code)

### Quy trình bắt buộc mỗi vòng làm việc

1. **ĐỌC FILE NÀY** trước khi code bất cứ gì.
2. **QUÉT PROJECT**: scan solution, controllers, services, models, views, migrations, config, static assets, database scripts, tests.
3. **ĐỐI CHIẾU** từng mục trong checklist với code thực tế.
4. **CẬP NHẬT TRẠNG THÁI** theo quy tắc:
   - `DONE` = đã code, build được, chạy đúng luồng chính, có xử lý lỗi → nhận **100% trọng số**
   - `PARTIAL-HIGH` = luồng chính chạy nhưng thiếu polish/edge case → nhận **70% trọng số**
   - `PARTIAL` = có code nhưng chưa đủ nghiệp vụ hoặc chưa test → nhận **40% trọng số**
   - `TODO` = chưa có hoặc chỉ stub → **0%**
   - `BLOCKED` = thiếu dependency, ghi rõ lý do → **0%**
5. **TÍNH % TỔNG** = Σ (trọng số nhóm × % thực tế của nhóm)
6. **IN BÁO CÁO** theo mẫu ở cuối file.
7. **CODE TIẾP** theo thứ tự ưu tiên (mục 0.2).
8. **GHI CHANGELOG** ở cuối file.
9. **LẶP LẠI** từ bước 2 cho đến khi đạt 100%.

### Thứ tự ưu tiên code

```
Đợt 0 (Foundation):  G00 Database + G01 Infrastructure — không có thì không chạy được
Đợt 1 (Auth core):   G02 Xác thực cơ bản (đăng ký, đăng nhập, JWT)
Đợt 2 (Business):    G03 Tài khoản tài chính → G04 Danh mục → G05 Giao dịch (lõi nhất)
Đợt 3 (Budget):      G07 Ngân sách → G08 Mục tiêu → G09 Nợ
Đợt 4 (Report):      G11 Dashboard → G12 Xuất báo cáo → G10 Giao dịch định kỳ
Đợt 5 (System):      G13 Thông báo → G14 Audit → G15 Admin
Đợt 6 (AI):          G16 AI RAG → G17 AI Budget → G18 AI Anomaly
Đợt 7 (Polish):      G06 File đính kèm → G19 UI Template → G20 Test/Seed/Deploy
```

Khi gặp build error hoặc runtime error → sửa ngay, bất kể thứ tự.

### Quy tắc quan trọng

1. **KHÔNG BAO GIỜ** cập nhật `TaiKhoan.SoDu` trực tiếp từ code C# — chỉ qua trigger khi thao tác `GiaoDich`
2. **KHÔNG BAO GIỜ** lưu API key trong source code — dùng user-secrets hoặc env vars
3. Mọi output AI **BẮT BUỘC** kèm disclaimer
4. `AnomalyDetectionService` chạy fire-and-forget — lỗi KHÔNG bubble up
5. `KhuyenNghiAI` hết hạn sau 12 giờ
6. Không tuyên bố 100% nếu `dotnet build` còn lỗi hoặc còn G bắt buộc ở TODO

---

## 1. TECH STACK

```
Backend   : ASP.NET Core 8 MVC, C# 12
ORM       : Entity Framework Core 8 (Database First), Npgsql provider
Database  : PostgreSQL 16 + pgvector extension
Frontend  : Razor Views (.cshtml) + Corona free dark Bootstrap admin template
Charts    : Chart.js 4.x
Icons     : Material Design Icons
Auth      : JWT + Refresh Token + Google OAuth 2.0 + 2FA via Email OTP
AI        : Google Gemini API (gemini-2.0-flash inference, text-embedding-004 embedding)
Scheduler : Hangfire hoặc .NET BackgroundService
Export    : ClosedXML/EPPlus (Excel), QuestPDF/DinkToPdf (PDF)
```

### Dark theme

```
Nền chính : #1a1a2e
Nền phụ   : #16213e
Màu nhấn  : #e94560
Text chính: #e0e0e0
```

### Cấu trúc thư mục

```
/Controllers/
/Models/ hoặc /Entities/
/ViewModels/
/Views/
/Services/
/Repositories/        (nếu dùng Repository pattern)
/wwwroot/             (Corona template assets)
/Areas/Admin/         (khu vực admin)
/SQL/                 (migration scripts, triggers, seed)
```

---

## 2. BẢNG TỔNG HỢP TIẾN ĐỘ

> AI agent cập nhật bảng này sau mỗi vòng code.

| Mã | Nhóm chức năng | Trọng số | Tasks | Trạng thái | % thực tế | Bằng chứng |
|---|---|---:|---:|---|---:|---|
| G00 | Cơ sở dữ liệu (22 bảng, triggers, views, indexes) | 5% | 22 | PARTIAL-HIGH | 70 | `QLTC_v4_v5_merged.sql` có 22 bảng, pgvector, views/functions/triggers/indexes; chưa tách đủ file SQL yêu cầu |
| G01 | Infrastructure & DevOps | 3% | 8 | PARTIAL-HIGH | 70 | ASP.NET Core 8 MVC, EF Core/Npgsql, DI, background service, README; chưa có Hangfire đúng yêu cầu |
| G02 | Xác thực, tài khoản người dùng, phân quyền | 8% | 12 | PARTIAL | 40 | Auth cookie, OTP forgot/2FA, Google, profile/password/sessions; thiếu JWT/refresh endpoint và email verify |
| G03 | Quản lý tài khoản tài chính | 7% | 6 | PARTIAL-HIGH | 70 | `TaiKhoanController`, service, views; cần kiểm thử trigger số dư end-to-end |
| G04 | Danh mục & Nhãn | 6% | 8 | PARTIAL | 40 | Danh mục có CRUD; nhãn mới nằm trong giao dịch, thiếu NhanTuController/views riêng |
| G05 | Quản lý giao dịch thu/chi/chuyển khoản | 12% | 14 | PARTIAL-HIGH | 70 | CRUD, filter, tag, upload, anomaly fire-and-forget; thiếu import hàng loạt/đủ export theo filter |
| G06 | File đính kèm hóa đơn/biên lai | 3% | 4 | PARTIAL-HIGH | 70 | Upload GUID/path-safe và metadata trong `GiaoDichService`; thiếu controller riêng/preview đầy đủ |
| G07 | Ngân sách và cảnh báo 80%/100% | 8% | 7 | PARTIAL-HIGH | 70 | Controller/service/views + trigger SQL; cần kiểm thử cảnh báo/reset tháng |
| G08 | Mục tiêu tiết kiệm | 5% | 6 | PARTIAL-HIGH | 70 | Controller/service/views + trigger/view SQL; cần kiểm thử hoàn thành/thông báo |
| G09 | Nợ/vay mượn và lịch sử trả nợ | 5% | 6 | PARTIAL-HIGH | 70 | Controller/service/views + trigger/view SQL; cần kiểm thử nhắc hạn |
| G10 | Giao dịch định kỳ/scheduler | 4% | 5 | PARTIAL-HIGH | 70 | Controller/service/background job; chưa có Hangfire/catch-up đầy đủ |
| G11 | Dashboard, thống kê, biểu đồ | 8% | 10 | PARTIAL-HIGH | 70 | Dashboard/service/view/chart assets; cần kiểm thử đủ chart/filter khi DB trống |
| G12 | Xuất báo cáo Excel/PDF | 3% | 4 | PARTIAL-HIGH | 70 | `BaoCaoService` dùng ClosedXML/QuestPDF; cần xác nhận font/filter/tên file |
| G13 | Thông báo | 4% | 5 | PARTIAL-HIGH | 70 | Service/controller/view + badge nav; email thông báo và scheduler cần hoàn thiện |
| G14 | Audit log & Cấu hình người dùng | 3% | 4 | PARTIAL | 40 | Có trigger audit giao dịch + cấu hình UI; thiếu audit đầy đủ/admin audit |
| G15 | Admin quản trị | 4% | 6 | TODO | 0 | Chưa thấy `AdminController` hoặc `Areas/Admin` |
| G16 | AI cố vấn vĩ mô (RAG) | 6% | 14 | PARTIAL | 40 | AIAdvisor/Gemini/cache cơ bản; thiếu crawler/embed pipeline và RAG SQL/service đầy đủ |
| G17 | AI lập kế hoạch ngân sách tự động | 2% | 7 | PARTIAL | 40 | Có AIBudget service/view; cần kiểm thử/upsert/ít dữ liệu |
| G18 | AI phát hiện giao dịch bất thường | 2% | 8 | PARTIAL-HIGH | 70 | Có prefilter + fire-and-forget + thông báo; cần kiểm thử tỉ lệ gọi Gemini |
| G19 | Giao diện Corona dark + responsive UX | 3% | 5 | PARTIAL-HIGH | 70 | Corona assets/layout/nav/sidebar; còn text mojibake ở nhiều view |
| G20 | Kiểm thử, seed data, build/deploy readiness | 2% | 5 | PARTIAL-HIGH | 70 | `dotnet build` thành công, README cập nhật; thiếu seed demo/test/deploy checklist |
| | **TỔNG** | **100%** | **166** | | **61.8%** | Build OK, 1 warning file `obj` bị khóa |

---

## 3. CHI TIẾT TỪNG NHÓM

---

### G00 — CƠ SỞ DỮ LIỆU (5%, 22 tasks)

**Files cần có:** `SQL/schema.sql`, `SQL/triggers.sql`, `SQL/functions.sql`, `SQL/views.sql`, `SQL/indexes.sql`, `SQL/seed_danhmuc.sql`

#### Bảng dữ liệu
- [ ] **G00.01** Tạo database `quanlytaichinhcanhan` với encoding UTF8
- [ ] **G00.02** Cài extension `pgvector`
- [ ] **G00.03** Bảng `NguoiDung` — HoTen, Email (UNIQUE), MatKhauHash (BCrypt), GoogleID, VaiTro (User/Admin), TrangThai (Active/Locked/Deleted)
- [ ] **G00.04** Bảng `MaXacThuc` — OTP cho 2FA và quên mật khẩu, LoaiMa (QuenMatKhau/XacThuc2FA/XacThucEmail), chống brute-force (SoLanSai)
- [ ] **G00.05** Bảng `PhienDangNhap` — RefreshToken UNIQUE, ThietBi, TrinhDuyet, DiaChiIP, TrangThai
- [ ] **G00.06** Bảng `DanhMuc` — cây 2 cấp (DanhMucChaID), LoaiDanhMuc (Thu/Chi), NguoiDungID NULL = hệ thống
- [ ] **G00.07** Bảng `NhanTu` — tags tự do, UNIQUE (NguoiDungID, TenNhanTu)
- [ ] **G00.08** Bảng `TaiKhoan` — 6 loại (TienMat/NganHang/ViDienTu/TheTinDung/TietKiem/Khac), SoDu NUMERIC(18,0), TinhVaoTongTai
- [ ] **G00.09** Bảng `GiaoDich` — Thu/Chi/ChuyenKhoan, CHECK (ChuyenKhoan → TaiKhoanNhanID NOT NULL), SoTien > 0
- [ ] **G00.10** Bảng `GiaoDich_NhanTu` — N-N, ON DELETE CASCADE
- [ ] **G00.11** Bảng `FileDinhKem` — GiaoDichID FK, TenFile, DuongDan, LoaiFile, KichThuoc, NoiDungOCR
- [ ] **G00.12** Bảng `GiaoDichDinhKy` — ChuKy (HangNgay/HangTuan/HangThang+), NgayThucHienTiepTheo
- [ ] **G00.13** Bảng `NganSach` — UNIQUE (NguoiDungID, DanhMucID, Thang, Nam), CanhBao80, CanhBao100
- [ ] **G00.14** Bảng `MucTieu` — SoTienMucTieu, SoTienHienTai, NgayMucTieu, TrangThai
- [ ] **G00.15** Bảng `NapMucTieu` — lịch sử nạp/rút mục tiêu
- [ ] **G00.16** Bảng `No_VayMuon` — ToiVay/ToiChoVay, LaiSuat, NgayDaoHan, TrangThai
- [ ] **G00.17** Bảng `LichSuTraNo` — SoTienTra, NgayTra
- [ ] **G00.18** Bảng `ThongBao` — LoaiThongBao, TieuDe, NoiDung, DaDoc, HanhDong (deep link)
- [ ] **G00.19** Bảng `AuditLog` — BangDuLieu, HanhDong, GiaTriCu JSONB, GiaTriMoi JSONB, DiaChiIP
- [ ] **G00.20** Bảng `CauHinhNguoiDung` — NgayBatDauTuan, BatThongBao, JSONB mở rộng
- [ ] **G00.21** Bảng AI: `NguonTin`, `TinTucViMo`, `TinTuc_Chunk` (vector(768)), `KhuyenNghiAI`
- [ ] **G00.22** Triggers + Functions + Views + Indexes đầy đủ:
  - Triggers: `fn_SoDu_Insert`, `fn_SoDu_Delete`, `fn_SoDu_Update`, `fn_NganSach_Auto`, `fn_CapNhatNo`, `fn_CapNhatMucTieu`, `fn_AuditLog`, `fn_TinTuc_DanhDauXuLy`, `fn_KhuyenNghi_SetHetHan`, `fn_KhuyenNghi_ThongBao`
  - Functions: `sp_Dashboard`, `sp_ThongKeThuChi`, `sp_SoSanhThang`, `sp_DonDepDuLieuAI`, `fn_TimChunkLienQuan`, `fn_LayDuLieuRAG`, `fn_LayKhuyenNghiActive`
  - Views: `vw_GiaoDichChiTiet`, `vw_DongTienTichLuy`, `vw_CoCauTaiSan`, `vw_TaiSanRong`, `vw_No`, `vw_MucTieu`, `vw_ThongKe_ModuleAI`, `vw_KhuyenNghiHienTai`
  - Indexes: ≥30 indexes bao gồm HNSW cho `TinTuc_Chunk.Embedding` (m=16, ef_construction=64), partial indexes

**Yêu cầu kỹ thuật:**
- FK dùng đúng ON DELETE (CASCADE / SET NULL / RESTRICT)
- Trigger xử lý số dư, ngân sách, nợ, mục tiêu — code C# KHÔNG duplicate logic trigger

---

### G01 — INFRASTRUCTURE & DEVOPS (3%, 8 tasks)

**Files cần có:** `Program.cs`, `appsettings.json`, `appsettings.Development.json`, `README.md`

- [ ] **G01.01** Project ASP.NET Core 8 MVC — `Controllers/`, `Services/`, `Models/`, `ViewModels/`, `Views/`
- [ ] **G01.02** EF Core Database First — scaffold từ PostgreSQL, DbContext dùng Npgsql provider
- [ ] **G01.03** `appsettings.json`: ConnectionString, JWT secret, Gemini API key, SMTP config, Upload path
- [ ] **G01.04** Dependency Injection: đăng ký Services đúng scope (Scoped cho DB-related, Singleton cho config)
- [ ] **G01.05** Hangfire background jobs: scheduler giao dịch định kỳ, crawler tin tức, dọn dẹp AI data
- [ ] **G01.06** Middleware pipeline: Authentication → Authorization → Error handling → Request logging
- [ ] **G01.07** BaseController/filter kiểm tra JWT, auto-redirect khi expired
- [ ] **G01.08** README.md: hướng dẫn setup PostgreSQL + pgvector, EF scaffold, cấu hình API keys, chạy project

**Yêu cầu kỹ thuật:**
- Không commit API key vào git
- `AnomalyDetectionService` đăng ký Scoped (không Singleton — tránh DbContext leak)

---

### G02 — XÁC THỰC & TÀI KHOẢN NGƯỜI DÙNG (8%, 12 tasks)

**Files cần có:**
- `Controllers/AuthController.cs` → Register, Login, GoogleLogin, GoogleCallback, Verify2FA, ForgotPassword, ResetPassword, Logout
- `Controllers/AccountController.cs` → Profile, ChangePassword, Sessions, RevokeSession
- `Services/AuthService.cs` → RegisterAsync, LoginAsync, HandleGoogleCallbackAsync, RefreshTokenAsync
- `Services/OtpService.cs` → GenerateOtpAsync, VerifyOtpAsync
- `Services/SessionService.cs`
- `ViewModels/RegisterViewModel.cs`, `LoginViewModel.cs`, `ProfileViewModel.cs`
- `Views/Auth/` (Login, Register, ForgotPassword, ResetPassword, Verify2FA)
- `Views/Account/` (Profile, ChangePassword, Sessions)

- [ ] **G02.01** Đăng ký email + mật khẩu (BCrypt hash, ≥8 ký tự), validate email UNIQUE
- [ ] **G02.02** Đăng nhập → JWT Access Token (15 phút) + Refresh Token (7 ngày) lưu vào `PhienDangNhap`
- [ ] **G02.03** Refresh Token endpoint — cấp Access Token mới không cần đăng nhập lại
- [ ] **G02.04** Đăng xuất — revoke RefreshToken
- [ ] **G02.05** Google OAuth 2.0 — tạo mới nếu chưa có, link nếu email trùng
- [ ] **G02.06** Xác thực email OTP khi đăng ký (SMTP/SendGrid)
- [ ] **G02.07** Quên mật khẩu — gửi OTP qua email, đặt lại mật khẩu (token 1 lần, hết hạn 15 phút)
- [ ] **G02.08** 2FA tùy chọn — gửi OTP email mỗi lần đăng nhập (bật/tắt trong cài đặt)
- [ ] **G02.09** Giới hạn đăng nhập sai: ≥5 lần → khóa 15 phút, hiển thị thông báo rõ
- [ ] **G02.10** BaseController/middleware kiểm tra JWT, tự redirect nếu expired
- [ ] **G02.11** Xem danh sách thiết bị đang đăng nhập, đăng xuất từ xa từng thiết bị
- [ ] **G02.12** Cập nhật hồ sơ (HoTen, AnhDaiDien, NgaySinh, GioiTinh), đổi mật khẩu

**Điều kiện DONE:**
- Build chạy được, login xong vào dashboard
- Admin vào được /admin, User không vào được
- Email không tồn tại → thông báo "đã gửi" (tránh user enumeration)
- JWT claims: NguoiDungID, Email, VaiTro

---

### G03 — TÀI KHOẢN TÀI CHÍNH (7%, 6 tasks)

**Files cần có:**
- `Controllers/TaiKhoanController.cs` → Index, Create, Edit, Detail, ToggleStatus
- `ViewModels/TaiKhoanViewModel.cs`
- `Views/TaiKhoan/` (Index, Create, Edit, Detail)
- `Services/TaiKhoanService.cs`

- [ ] **G03.01** CRUD tài khoản: 6 loại (TienMat, NganHang, ViDienTu, TheTinDung, TietKiem, Khac)
- [ ] **G03.02** Cập nhật thông tin (tên, loại, HanMucTinDung, NgaySaoKe, TenNganHang, SoTaiKhoan)
- [ ] **G03.03** Kích hoạt / vô hiệu hóa (xóa mềm, không xóa cứng nếu đã có giao dịch)
- [ ] **G03.04** Xem chi tiết: số dư hiện tại, lịch sử giao dịch gần nhất
- [ ] **G03.05** Tổng hợp số dư tất cả tài khoản, phân biệt TinhVaoTongTai = TRUE/FALSE
- [ ] **G03.06** Trigger `fn_SoDu_Insert/Update/Delete` hoạt động đúng cho 3 loại giao dịch

**Điều kiện DONE:**
- Số dư KHÔNG BAO GIỜ cập nhật thủ công từ UI — chỉ qua giao dịch/trigger
- TheTinDung hiển thị HanMucTinDung + số dư khả dụng
- Không lộ tài khoản người dùng khác

---

### G04 — DANH MỤC & NHÃN (6%, 8 tasks)

**Files cần có:**
- `Controllers/DanhMucController.cs`, `Controllers/NhanTuController.cs`
- `Views/DanhMuc/`, `Views/NhanTu/`
- `Services/DanhMucService.cs`, `Services/NhanTuService.cs`
- `SQL/seed_danhmuc.sql` → ≥10 danh mục Thu + ≥15 danh mục Chi

- [ ] **G04.01** Seed danh mục mặc định: Thu (Lương, Thưởng, Đầu tư...) + Chi (Ăn uống, Di chuyển, Nhà ở, Giải trí, Y tế, Giáo dục...)
- [ ] **G04.02** Xem danh sách danh mục dạng cây (cha → con)
- [ ] **G04.03** Tạo danh mục tùy chỉnh riêng (NguoiDungID != NULL)
- [ ] **G04.04** Sửa, xóa mềm danh mục tùy chỉnh (KHÔNG xóa danh mục hệ thống)
- [ ] **G04.05** Dropdown chọn danh mục 2 cấp khi tạo giao dịch (chỉ hiện đúng loại Thu/Chi)
- [ ] **G04.06** CRUD nhãn (NhanTu) — tạo, đổi tên, xóa
- [ ] **G04.07** Gắn/bỏ nhãn vào giao dịch (N-N qua GiaoDich_NhanTu), multi-select UI
- [ ] **G04.08** Lọc giao dịch theo nhãn

---

### G05 — QUẢN LÝ GIAO DỊCH (12%, 14 tasks)

**Files cần có:**
- `Controllers/GiaoDichController.cs` → Index, Create, Edit, Delete, Detail
- `ViewModels/GiaoDichViewModel.cs`, `GiaoDichFilterViewModel.cs`
- `Views/GiaoDich/` (Index, Create, Edit, Detail)
- `Services/GiaoDichService.cs`

- [ ] **G05.01** Tạo giao dịch Thu — chọn tài khoản, danh mục, số tiền, ngày, mô tả
- [ ] **G05.02** Tạo giao dịch Chi
- [ ] **G05.03** Tạo giao dịch ChuyenKhoan — tài khoản nguồn + đích, TaiKhoanNhanID ≠ TaiKhoanID
- [ ] **G05.04** Sửa giao dịch — trigger hoàn tác số dư cũ + áp số dư mới
- [ ] **G05.05** Xóa giao dịch — trigger hoàn tác số dư, xác nhận trước khi xóa (modal)
- [ ] **G05.06** Danh sách giao dịch phân trang (20 items/trang), sắp xếp mới nhất trước
- [ ] **G05.07** Tìm kiếm theo từ khóa (MoTa, GhiChu)
- [ ] **G05.08** Lọc theo: loại, danh mục, tài khoản, khoảng thời gian, nhãn, hình thức thanh toán
- [ ] **G05.09** Gắn nhiều nhãn cho giao dịch (multi-select tag input)
- [ ] **G05.10** Đính kèm file hóa đơn/biên lai (JPG, PNG, PDF, ≤5MB) — xem G06
- [ ] **G05.11** Xem chi tiết giao dịch đầy đủ (dùng view `vw_GiaoDichChiTiet`)
- [ ] **G05.12** Import giao dịch hàng loạt qua CSV/Excel (bỏ qua trùng MaGiaoDichNganHang)
- [ ] **G05.13** Xuất giao dịch ra Excel (.xlsx) theo bộ lọc
- [ ] **G05.14** Xuất giao dịch ra PDF (báo cáo tháng)

**Validate:** SoTien > 0, NgayGiaoDich không ở tương lai quá 1 ngày, AuditLog ghi nhận mọi CUD

**Điều kiện DONE:**
- CRUD chạy ổn định, số dư tài khoản đúng sau mỗi thao tác
- Không lộ dữ liệu người dùng khác
- Lọc/tìm kiếm hoạt động, URL bookmark được

---

### G06 — FILE ĐÍNH KÈM (3%, 4 tasks)

**Files cần có:** `Controllers/FileDinhKemController.cs`, `Services/FileService.cs`

- [ ] **G06.01** Upload file hợp lệ (.jpg, .jpeg, .png, .pdf), giới hạn theo config `Upload:MaxFileSizeBytes`
- [ ] **G06.02** Lưu file với tên GUID (tránh path traversal), metadata vào `FileDinhKem`
- [ ] **G06.03** Xem preview ảnh / link PDF trong chi tiết giao dịch
- [ ] **G06.04** Xóa file đính kèm → xóa cả file vật lý + record DB

---

### G07 — NGÂN SÁCH (8%, 7 tasks)

**Files cần có:**
- `Controllers/NganSachController.cs` → Index, Create, Edit, Delete, AISuggest
- `Views/NganSach/` (Index, Create, Edit, AISuggest)
- `Services/NganSachService.cs`

- [ ] **G07.01** Tạo ngân sách: DanhMucID + Thang + Nam + SoTienGioiHan, UNIQUE per user/category/month
- [ ] **G07.02** Sửa số tiền giới hạn
- [ ] **G07.03** Xóa ngân sách
- [ ] **G07.04** Dashboard ngân sách: progress bar (xanh < 80%, vàng 80-100%, đỏ > 100%), bộ lọc tháng/năm
- [ ] **G07.05** Trigger `fn_NganSach_Auto` tự động cập nhật SoTienDaChiTieu khi có giao dịch Chi
- [ ] **G07.06** Cảnh báo 80% → INSERT ThongBao (cờ CanhBao80, không gửi lại)
- [ ] **G07.07** Cảnh báo 100% → INSERT ThongBao (cờ CanhBao100)

**Yêu cầu kỹ thuật:** CanhBao80/CanhBao100 reset FALSE đầu tháng mới. Trigger xử lý cả danh mục cha.

---

### G08 — MỤC TIÊU TIẾT KIỆM (5%, 6 tasks)

**Files cần có:** `Controllers/MucTieuController.cs`, `Views/MucTieu/`, `Services/MucTieuService.cs`

- [ ] **G08.01** Tạo mục tiêu: tên, SoTienMucTieu, NgayMucTieu, loại (TietKiem/MuaSam/DuLich/KhanCap/Khac)
- [ ] **G08.02** Nạp tiền → INSERT NapMucTieu (liên kết GiaoDichID tùy chọn)
- [ ] **G08.03** Rút tiền (SoTien âm), không vượt SoTienHienTai
- [ ] **G08.04** Trigger `fn_CapNhatMucTieu` tự cập nhật SoTienHienTai, đánh dấu HoanThanh
- [ ] **G08.05** ThongBao khi hoàn thành (loại `MucTieuHoanThanh`)
- [ ] **G08.06** Progress bar + số ngày còn lại + cần tiết kiệm bao nhiêu/tháng (dùng `vw_MucTieu`)

---

### G09 — NỢ & VAY MƯỢN (5%, 6 tasks)

**Files cần có:** `Controllers/NoController.cs`, `Views/No/`, `Services/NoService.cs`

- [ ] **G09.01** Tạo khoản nợ: ToiVay/ToiChoVay, đối tác, SoTienGoc, LaiSuat, NgayVay, NgayDaoHan
- [ ] **G09.02** Ghi nhận trả nợ → INSERT LichSuTraNo
- [ ] **G09.03** Trigger `fn_CapNhatNo` tự động: SoTienDaTra, TrangThai (ChuaTra → DangTra → DaTra)
- [ ] **G09.04** ThongBao khi tất toán
- [ ] **G09.05** Xem lịch sử trả nợ, ConLai = SoTienGoc - SoTienDaTra (dùng `vw_No`)
- [ ] **G09.06** Danh sách nợ phân loại: đang trả, quá hạn (IsQuaHan), đã tất toán

---

### G10 — GIAO DỊCH ĐỊNH KỲ (4%, 5 tasks)

**Files cần có:** `Controllers/GiaoDichDinhKyController.cs`, `Services/SchedulerService.cs`

- [ ] **G10.01** Tạo template: tài khoản, danh mục, loại, số tiền, ChuKy (HangNgay/HangTuan/HaiTuan/HangThang/HangQuy/HangNam)
- [ ] **G10.02** Sửa / vô hiệu hóa template
- [ ] **G10.03** Scheduler chạy hàng ngày, tạo giao dịch khi đến NgayThucHienTiepTheo (NguonDuLieu = 'DinhKy')
- [ ] **G10.04** Cập nhật NgayThucHienTiepTheo, tăng SoLanDaTao
- [ ] **G10.05** Xem lịch sử giao dịch từ template, catch-up nếu scheduler bị bỏ lỡ

---

### G11 — DASHBOARD & THỐNG KÊ (8%, 10 tasks)

**Files cần có:**
- `Controllers/DashboardController.cs`
- `Views/Dashboard/Index.cshtml`
- `Services/DashboardService.cs` hoặc `BaoCaoService.cs`

- [ ] **G11.01** Cards: TongThu, TongChi, ThangDu, TongSoDu, TongTaiSan, TongNo, TongChoVay (dùng `sp_Dashboard`)
- [ ] **G11.02** Biểu đồ cột: thu/chi theo danh mục (Chart.js Bar, dùng `sp_ThongKeThuChi`)
- [ ] **G11.03** Biểu đồ tròn/donut: cơ cấu chi tiêu (Chart.js Doughnut)
- [ ] **G11.04** Biểu đồ đường: dòng tiền tích lũy theo ngày (Chart.js Line, dùng `vw_DongTienTichLuy`)
- [ ] **G11.05** Biểu đồ ngang: số dư tài khoản (Chart.js HorizontalBar, dùng `vw_CoCauTaiSan`)
- [ ] **G11.06** So sánh tháng hiện tại vs tháng trước (dùng `sp_SoSanhThang`)
- [ ] **G11.07** Tổng tài sản ròng = Tổng tài sản - Tổng nợ (dùng `vw_TaiSanRong`)
- [ ] **G11.08** Danh sách 5 giao dịch gần nhất
- [ ] **G11.09** Ngân sách sắp vượt/vượt + mục tiêu đang thực hiện
- [ ] **G11.10** Bộ lọc tháng/năm tùy chọn

**Yêu cầu:** Charts responsive, dark theme. Dashboard không lỗi khi chưa có dữ liệu.

---

### G12 — XUẤT BÁO CÁO (3%, 4 tasks)

**Files cần có:** `Controllers/BaoCaoController.cs`, `Services/ExportService.cs`

- [ ] **G12.01** Xuất Excel: danh sách giao dịch + tổng thu/chi (ClosedXML hoặc EPPlus)
- [ ] **G12.02** Xuất PDF: báo cáo tổng hợp tháng với logo, tên user, kỳ báo cáo (QuestPDF hoặc DinkToPdf)
- [ ] **G12.03** Bộ lọc: khoảng thời gian, tài khoản, danh mục, loại giao dịch
- [ ] **G12.04** File tải về: `BaoCao_YYYY_MM.xlsx` / `.pdf`, tiếng Việt không lỗi font, số tiền VND

---

### G13 — THÔNG BÁO (4%, 5 tasks)

**Files cần có:** `Controllers/ThongBaoController.cs`, `Views/ThongBao/`, `Services/ThongBaoService.cs`

- [ ] **G13.01** Hiển thị danh sách thông báo (badge đếm chưa đọc trên nav bar)
- [ ] **G13.02** Đánh dấu đã đọc từng thông báo hoặc tất cả
- [ ] **G13.03** Deep link: nhấn thông báo → điều hướng đến đúng màn hình (trường HanhDong)
- [ ] **G13.04** Scheduler hàng ngày: nhắc nợ đến hạn (≤7 ngày) → ThongBao loại `NhacNo`
- [ ] **G13.05** Gửi email thông báo qua SMTP (tùy chọn BatThongBao trong CauHinhNguoiDung)

**Yêu cầu:** Index `IDX_ThongBao_ChuaDoc` cho query nhanh. Thông báo tạo bởi trigger/scheduler.

---

### G14 — AUDIT LOG & CẤU HÌNH (3%, 4 tasks)

- [ ] **G14.01** Trigger/middleware ghi AuditLog cho CUD giao dịch, thay đổi mật khẩu, thay đổi email, đăng nhập thất bại
- [ ] **G14.02** AuditLog gồm: NguoiDungID, HanhDong, BangDuLieu, KhoaChinh, GiaTriCu (JSON), GiaTriMoi (JSON), DiaChiIP, ThoiGian
- [ ] **G14.03** Admin xem AuditLog (user thường không xem được)
- [ ] **G14.04** CauHinhNguoiDung: NgayBatDauTuan, NgayBatDauThang, BatThongBao, BatThongBaoAI — trang cài đặt UI

---

### G15 — ADMIN (4%, 6 tasks)

**Files cần có:** `Controllers/AdminController.cs` (hoặc `Areas/Admin/`), `Views/Admin/`

- [ ] **G15.01** Danh sách người dùng: tên, email, trạng thái, ngày tạo, lần đăng nhập cuối → khóa/mở khóa
- [ ] **G15.02** Quản lý NguonTin: thêm/sửa/bật/tắt, loại nguồn, DoTinCay 1-10, URL
- [ ] **G15.03** Dashboard admin: thống kê module AI (`vw_ThongKe_ModuleAI`) — số lần gọi, token, tỷ lệ hài lòng
- [ ] **G15.04** Xem AuditLog toàn hệ thống
- [ ] **G15.05** Scheduler `sp_DonDepDuLieuAI` — dọn tin cũ >90 ngày, expire cache; chạy 2:00 AM
- [ ] **G15.06** Middleware `[Authorize(Roles = "Admin")]` cho mọi route `/admin/*`

---

### G16 — AI CỐ VẤN VĨ MÔ / RAG (6%, 14 tasks)

**Files cần có:**
- `Services/NewsCrawlerService.cs`, `Services/EmbeddingService.cs`, `Services/RAGService.cs`
- `Controllers/AIAdvisorController.cs`
- `Views/AIAdvisor/`

- [ ] **G16.01** `NewsCrawlerService` — crawl tin RSS/API mỗi 30 phút
- [ ] **G16.02** Lưu vào `TinTucViMo`, chống trùng UNIQUE URL
- [ ] **G16.03** Chunk 300-500 từ, overlap 50 từ
- [ ] **G16.04** Gọi Gemini `text-embedding-004` → vector 768D → lưu `TinTuc_Chunk`
- [ ] **G16.05** Đánh dấu `TinTucViMo.DaXuLy = TRUE` sau embed
- [ ] **G16.06** `fn_TimChunkLienQuan` — semantic search cosine similarity + DoTinCay
- [ ] **G16.07** `fn_LayDuLieuRAG` — tổng hợp dữ liệu cá nhân + vĩ mô → JSONB
- [ ] **G16.08** `RAGService` — prompt 4 phần (vai trò + chunks + hồ sơ user JSON không PII + schema), gọi Gemini Flash, temperature=0.3
- [ ] **G16.09** Parse JSON output: `{ tom_tat_thi_truong, nhiet_ke, diem_rui_ro, kich_ban[], mien_tru_trach_nhiem }`
- [ ] **G16.10** Cache 12 giờ trong `KhuyenNghiAI` (trigger set NgayHetHan)
- [ ] **G16.11** `fn_LayKhuyenNghiActive` kiểm tra cache trước khi gọi LLM
- [ ] **G16.12** Trigger `fn_KhuyenNghi_ThongBao` — tạo ThongBao khi DiemRuiRo ≥ 8
- [ ] **G16.13** UI: NhietKeTT, DiemRuiRo, kịch bản, trích dẫn nguồn [Chunk #ID], disclaimer nổi bật
- [ ] **G16.14** Nút feedback (👍/👎) cập nhật `PhanHoiNguoiDung`

**Yêu cầu:** Rate limit semaphore ≤10 req/phút. Retry 1 lần nếu JSON lỗi. Mọi prompt lưu audit. Gemini lỗi → các chức năng lõi vẫn chạy.

---

### G17 — AI LẬP KẾ HOẠCH NGÂN SÁCH (2%, 7 tasks)

**Files cần có:** `Services/AIBudgetService.cs`, `Views/NganSach/AISuggest.cshtml`

- [ ] **G17.01** Truy vấn lịch sử chi 3-6 tháng, GROUP BY DanhMucID
- [ ] **G17.02** Serialize SpendingHistory → JSON, prompt Role Prompting + Structured Output
- [ ] **G17.03** Gọi Gemini Flash, temperature=0.3, responseMimeType="application/json"
- [ ] **G17.04** Parse output: `{ deXuatNganSach[], tomTat, quyTacApDung }` (quy tắc 50/30/20)
- [ ] **G17.05** Màn hình: danh sách đề xuất kèm LyDo, user chỉnh sửa trước khi áp dụng
- [ ] **G17.06** Upsert vào NganSach theo (NguoiDungID, DanhMucID, Thang, Nam)
- [ ] **G17.07** Xử lý lỗi: ít lịch sử → "Cần ≥3 tháng dữ liệu", JSON lỗi → log + null

---

### G18 — AI PHÁT HIỆN GIAO DỊCH BẤT THƯỜNG (2%, 8 tasks)

**Files cần có:** `Services/AnomalyDetectionService.cs`, `Services/AIAnomalyService.cs`

- [ ] **G18.01** `PreFilterAsync` — tầng lọc C# không tốn API, kích hoạt sau INSERT giao dịch Chi
- [ ] **G18.02** Quy tắc 1: SoTien > 3× trung bình danh mục (cần ≥5 giao dịch lịch sử)
- [ ] **G18.03** Quy tắc 2: GioGiaoDich 23h-5h AND SoTien ≥ 500.000 VNĐ
- [ ] **G18.04** Quy tắc 3: Danh mục mới (chưa dùng) AND SoTien ≥ 2.000.000 VNĐ
- [ ] **G18.05** Nếu vượt ≥1 quy tắc → gọi Gemini, temperature=0.1
- [ ] **G18.06** Output: `{ laBatThuong, lyDo, diemRuiRo (1-10) }`
- [ ] **G18.07** Nếu bất thường → ThongBao loại `CanhBaoAI`, deep link đến giao dịch
- [ ] **G18.08** Fire-and-forget via `Task.Run` — lỗi chỉ ghi logger, KHÔNG rollback giao dịch

**Yêu cầu:** ~90% giao dịch bị lọc tầng C#, <10% gọi Gemini.

---

### G19 — GIAO DIỆN CORONA DARK + RESPONSIVE (3%, 5 tasks)

- [ ] **G19.01** Tích hợp Corona free dark Bootstrap admin template vào wwwroot
- [ ] **G19.02** Layout chung: sidebar (menu đầy đủ), topbar (search, notification bell, user menu), content area
- [ ] **G19.03** Menu gồm: Dashboard, Giao dịch, Tài khoản, Danh mục, Ngân sách, Mục tiêu, Nợ/vay, Giao dịch định kỳ, Báo cáo, AI cố vấn, Thông báo, Cài đặt, Admin (nếu admin)
- [ ] **G19.04** Tất cả view dùng cùng layout, dark theme nhất quán, responsive desktop/tablet/mobile
- [ ] **G19.05** Không vỡ giao diện, không lỗi đường dẫn CSS/JS/icon, không còn giao diện mặc định ASP.NET

---

### G20 — KIỂM THỬ, SEED DATA, BUILD/DEPLOY (2%, 5 tasks)

- [ ] **G20.01** `dotnet build` thành công, app chạy local
- [ ] **G20.02** Seed data: admin demo, user demo, danh mục hệ thống, tài khoản mẫu, giao dịch mẫu, nguồn tin mẫu
- [ ] **G20.03** Xử lý khi DB chưa có dữ liệu (không crash)
- [ ] **G20.04** Logging lỗi service/AI/scheduler
- [ ] **G20.05** README hướng dẫn: clone → restore → setup DB → cấu hình → chạy

---

## 4. DEFINITION OF DONE TOÀN PROJECT

Project chỉ đạt 100% khi thỏa TẤT CẢ:

- [ ] Tất cả G00–G20 đạt `DONE`
- [ ] `dotnet build` không lỗi
- [ ] App chạy local
- [ ] Đăng nhập user demo được → vào dashboard
- [ ] 15 luồng sau thao tác được không lỗi:
  1. Đăng nhập
  2. Tạo tài khoản tài chính
  3. Tạo danh mục
  4. Tạo giao dịch Thu
  5. Tạo giao dịch Chi
  6. Tạo chuyển khoản
  7. Số dư cập nhật đúng
  8. Tạo ngân sách → sinh cảnh báo 80%/100%
  9. Xem dashboard/biểu đồ
  10. Tạo mục tiêu + nạp tiền
  11. Tạo khoản nợ + trả nợ
  12. Xem thông báo
  13. Xuất báo cáo
  14. Truy cập AI cố vấn (hoặc nhận lỗi cấu hình AI thân thiện)
  15. Admin khóa/mở user + quản lý nguồn tin
- [ ] Không lộ dữ liệu giữa các user
- [ ] Không link menu chết, không view thiếu
- [ ] Không lỗi asset CSS/JS Corona template

---

## 5. MẪU BÁO CÁO TIẾN ĐỘ

```
╔══════════════════════════════════════════════════════════════╗
║              QLTC PROJECT — PROGRESS REPORT                  ║
╠══════════════════════════════════════════════════════════════╣
║  Scanned at  : YYYY-MM-DD HH:MM:SS                          ║
║  Total groups: 21 (166 tasks)                                ║
║  DONE        : NN groups (NN tasks)                          ║
║  PARTIAL     : NN groups                                     ║
║  TODO        : NN groups                                     ║
║  BLOCKED     : NN groups                                     ║
╠══════════════════════════════════════════════════════════════╣
║  WEIGHTED COMPLETION: XX.X%  [████████░░░░░░░░░░░░]          ║
╠══════════════════════════════════════════════════════════════╣
║  GROUP BREAKDOWN:                                            ║
║  [G00] Database             22/22  DONE  5.0%/5%   ✅        ║
║  [G01] Infrastructure        5/8   PART  2.1%/3%   🔄        ║
║  [G02] Auth                  0/12  TODO  0.0%/8%   ❌        ║
║  ...                                                         ║
╠══════════════════════════════════════════════════════════════╣
║  NEXT TO IMPLEMENT:                                          ║
║  → G02: Xác thực (Đợt 1)                                    ║
║  → G03: Tài khoản tài chính (Đợt 2)                         ║
╚══════════════════════════════════════════════════════════════╝
```

---

## 6. PROMPT MẪU CHO AI AGENT

```text
Bạn là coding agent cho project ASP.NET Core MVC quản lý tài chính cá nhân.
Trước khi code, đọc file MASTER_REQUIREMENTS.md.
Quét toàn bộ project, đối chiếu từng nhóm G00-G20 với code hiện tại.
Cập nhật bảng tiến độ (mục 2) và trạng thái từng task (mục 3).
Tính phần trăm hoàn thành có trọng số.
Nếu chưa 100%, tiếp tục code theo thứ tự ưu tiên trong mục 0.
Sau khi code, chạy dotnet build.
Cập nhật CHANGELOG ở cuối file: ngày, file đã sửa, chức năng hoàn thành, còn thiếu, % mới.
Không tuyên bố hoàn thành nếu build lỗi hoặc còn G bắt buộc chưa làm.
```

---

## 7. CHANGELOG

> AI agent ghi log dưới dòng này sau mỗi vòng code.

### Vòng 0 — Khởi tạo

- Trạng thái: merge từ 3 file nguồn (REQUIREMENTS.md + PROJECT_CHECKLIST.md + PROJECT_FUNCTION_REQUIREMENTS_CHECKLIST.md)
- Tổng: 21 nhóm, 166 tasks, trọng số 100%
- Tiến độ mặc định: 0%
- Bước tiếp: agent quét project thực tế, cập nhật bảng tiến độ, bắt đầu code

### Vòng 1 — 2026-05-28

- Đã quét project thực tế: solution, `.csproj`, `Program.cs`, appsettings, DbContext/entities, controllers, services, viewmodels, views, wwwroot Corona, SQL schema.
- Đã sửa cấu hình bảo mật: xóa secret thật khỏi `LuanVanTN/appsettings.Development.json`; giữ placeholder để dùng user-secrets/env vars.
- Đã cập nhật `README.md`: sửa đúng đường dẫn `QLTC_v4_v5_merged.sql`, đúng key Google OAuth/Email đang được app đọc.
- Đã bổ sung G02: `AccountController` với Profile, ChangePassword, Sessions, RevokeSession; thêm `ProfileViewModel`, `ChangePasswordViewModel`, `SessionViewModel`; thêm views `Views/Account/Profile.cshtml`, `ChangePassword.cshtml`, `Sessions.cshtml`; thêm link hồ sơ/thiết bị trên navbar.
- Đã siết password tối thiểu 8 ký tự cho đăng ký và reset password.
- Build: `dotnet build` thành công, 0 error, 1 warning do file `obj/Debug/net8.0/staticwebassets.upToDateCheck.txt` đang bị khóa.
- Tiến độ mới: 61.8% có trọng số. Còn thiếu lớn: JWT/refresh endpoint/email verify (G02), NhanTuController/views (G04), Admin area (G15), Hangfire đúng yêu cầu, AI crawler/embed pipeline và seed/test đầy đủ.
