# Quản Lý Tài Chính Cá Nhân

Ứng dụng ASP.NET Core MVC 8 quản lý tài chính cá nhân, dùng EF Core Database First với PostgreSQL 16, Npgsql và giao diện Corona dark admin.

## Yêu cầu

- .NET 8 SDK
- PostgreSQL 16
- Extension `pgvector`
- Script database: `docs/QLTC_v4_v5_merged.sql`

## Cấu hình

Không lưu mật khẩu thật/API key thật trong source. Ghi connection string bằng user-secrets:

```powershell
dotnet user-secrets init --project LuanVanTN
dotnet user-secrets set "ConnectionStrings:QLTaiChinh" "Host=localhost;Port=5432;Database=quanlytaichinhcanhan;Username=postgres;Password=YOUR_PASSWORD" --project LuanVanTN
```

Các khóa ngoài như Gemini, Google OAuth, JWT đặt trong `ExternalApis` bằng user-secrets hoặc biến môi trường.

## Khởi tạo database

```powershell
psql -U postgres -d quanlytaichinhcanhan -f docs/QLTC_v4_v5_merged.sql
```

## Chạy

```powershell
dotnet restore
dotnet build
dotnet run --project LuanVanTN
```

Route chính: `/Dashboard`.

## Upload

File hóa đơn lưu mặc định tại `LuanVanTN/wwwroot/uploads`. Có thể chỉnh `Upload:RootPath`, `Upload:MaxFileSizeBytes`, `Upload:AllowedExtensions`.

## Corona template

Template gốc nằm trong `docs/corona-free-dark-bootstrap-admin-template-1.0.0`. Project chỉ cần asset đã build ở `LuanVanTN/wwwroot/corona`; không cần `node_modules`, `gulpfile`, `package*.json`, documentation hoặc demo source trong project chính.
