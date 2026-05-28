# Quan Ly Tai Chinh Ca Nhan

Ung dung ASP.NET Core MVC 8 quan ly tai chinh ca nhan, dung Entity Framework Core Database First voi PostgreSQL va giao dien Corona Free Dark Bootstrap Admin Template.

## Yeu cau

- .NET 8 SDK hoac .NET 9 SDK co runtime ASP.NET Core 8
- PostgreSQL 16
- Extension `pgvector`
- Script database: `QLTC_v4_v5_merged.sql`

Project dang dung EF Core `8.0.26` va `Npgsql.EntityFrameworkCore.PostgreSQL` `8.0.11`, cung major version 8 nen phu hop voi target `net8.0`.

## Tao database

Tao database va cai extension truoc:

```powershell
createdb -U postgres quanlytaichinhcanhan
psql -U postgres -d quanlytaichinhcanhan -c "CREATE EXTENSION IF NOT EXISTS vector;"
psql -U postgres -d quanlytaichinhcanhan -f QLTC_v4_v5_merged.sql
```

Script hien gom 22 bang va cac view duoc code su dung, vi du `vw_giaodichchitiet`, `vw_ngansach`, `vw_muctieu`, `vw_no`, `vw_taisanrong`, `vw_cocautaisan`, `vw_khuyennghihientai`.

## Cau hinh connection string

Khong luu password/API key that trong source. `appsettings.json` chi de placeholder. Khi chay local, cau hinh bang user-secrets:

```powershell
dotnet user-secrets set "ConnectionStrings:QLTaiChinh" "Host=localhost;Port=5432;Database=quanlytaichinhcanhan;Username=postgres;Password=YOUR_PASSWORD" --project LuanVanTN
```

Hoac dung bien moi truong:

```powershell
$env:ConnectionStrings__QLTaiChinh="Host=localhost;Port=5432;Database=quanlytaichinhcanhan;Username=postgres;Password=YOUR_PASSWORD"
```

Neu dung Gemini, Google OAuth hoac JWT secret, dat qua user-secrets/bien moi truong theo cac key:

- `ExternalApis:GeminiApiKey`
- `Authentication:Google:ClientId`
- `Authentication:Google:ClientSecret`
- `ExternalApis:JwtSecret`
- `Email:Host`
- `Email:Username`
- `Email:Password`
- `Email:FromEmail`

## Chay project

```powershell
dotnet restore
dotnet build
dotnet run --project LuanVanTN
```

Trang dang nhap: `http://localhost:5041/Auth/Login`

Dashboard: `http://localhost:5041/Dashboard`

## Tai khoan demo

Script `docs/QLTC_v4_v5_merged.sql` khong seed san user demo trong bang `NguoiDung`. Tao tai khoan moi tu man hinh Register, hoac them seed rieng cho moi truong dev neu can demo co dinh.

## Upload va template

File upload luu mac dinh tai `LuanVanTN/wwwroot/uploads`. Co the cau hinh:

- `Upload:RootPath`
- `Upload:MaxFileSizeBytes`
- `Upload:AllowedExtensions`

Asset Corona dang dung nam trong `LuanVanTN/wwwroot/corona`. Template goc trong `docs/corona-free-dark-bootstrap-admin-template-1.0.0` chi de tham khao; `node_modules`, `package*.json` va `gulpfile.js` trong template khong can build project ASP.NET Core.
