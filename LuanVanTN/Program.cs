using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using QuanLyTaiChinhCaNhan;
using QuanLyTaiChinhCaNhan.Data;
using QuanLyTaiChinhCaNhan.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

builder.Services.AddControllersWithViews();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Auth/Login";
        options.LogoutPath = "/Auth/Logout";
        options.AccessDeniedPath = "/Auth/Login";
        options.Cookie.Name = "QLTaiChinh.Auth";
    });
builder.Services.AddAuthorization();
builder.Services.AddSession();
builder.Services.Configure<UploadOptions>(builder.Configuration.GetSection("Upload"));

builder.Services.AddDbContext<QuanLyTaiChinhDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("QLTaiChinh")));

builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<GiaoDichService>();
builder.Services.AddScoped<TaiKhoanService>();
builder.Services.AddScoped<DanhMucService>();
builder.Services.AddScoped<NganSachService>();
builder.Services.AddScoped<MucTieuService>();
builder.Services.AddScoped<NoVayMuonService>();
builder.Services.AddScoped<BaoCaoService>();
builder.Services.AddScoped<ThongBaoService>();
builder.Services.AddScoped<AIAdvisorService>();
builder.Services.AddScoped<AIBudgetService>();
builder.Services.AddScoped<AnomalyDetectionService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Dashboard}/{action=Index}/{id?}");

app.Run();
