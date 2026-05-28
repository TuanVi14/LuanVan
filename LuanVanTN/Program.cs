using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using QuanLyTaiChinhCaNhan;
using QuanLyTaiChinhCaNhan.BackgroundJobs;
using QuanLyTaiChinhCaNhan.Data;
using QuanLyTaiChinhCaNhan.Services;
using QuestPDF.Infrastructure;

var builder = WebApplication.CreateBuilder(args);
QuestPDF.Settings.License = LicenseType.Community;

if (builder.Environment.IsDevelopment())
{
    builder.Configuration.AddUserSecrets<Program>(optional: true, reloadOnChange: true);
}

builder.Configuration.AddEnvironmentVariables();

builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

builder.Services.AddControllersWithViews();
var authBuilder = builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Auth/Login";
        options.LogoutPath = "/Auth/Logout";
        options.AccessDeniedPath = "/Auth/AccessDenied";
        options.Cookie.Name = "QLTaiChinh.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.SlidingExpiration = true;
    });
var googleClientId = builder.Configuration["Authentication:Google:ClientId"];
var googleClientSecret = builder.Configuration["Authentication:Google:ClientSecret"];
if (!string.IsNullOrWhiteSpace(googleClientId) && !string.IsNullOrWhiteSpace(googleClientSecret))
{
    authBuilder.AddGoogle(options =>
    {
        options.ClientId = googleClientId;
        options.ClientSecret = googleClientSecret;
    });
}

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireRole(AppConstants.NguoiDung.VaiTroAdmin));
});
builder.Services.AddSession();
builder.Services.Configure<UploadOptions>(builder.Configuration.GetSection("Upload"));
builder.Services.Configure<EmailOptions>(builder.Configuration.GetSection("Email"));
builder.Services.Configure<GeminiOptions>(options =>
{
    options.ApiKey = builder.Configuration["ExternalApis:GeminiApiKey"] ?? string.Empty;
    options.Model = builder.Configuration["ExternalApis:GeminiModel"] ?? "gemini-1.5-flash";
});
builder.Services.AddHttpClient("Gemini", client => client.Timeout = TimeSpan.FromSeconds(45));

builder.Services.AddDbContext<QuanLyTaiChinhDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("QLTaiChinh")));

builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<EmailService>();
builder.Services.AddScoped<GeminiService>();
builder.Services.AddScoped<GiaoDichService>();
builder.Services.AddScoped<TaiKhoanService>();
builder.Services.AddScoped<DanhMucService>();
builder.Services.AddScoped<NganSachService>();
builder.Services.AddScoped<MucTieuService>();
builder.Services.AddScoped<NoVayMuonService>();
builder.Services.AddScoped<BaoCaoService>();
builder.Services.AddScoped<ThongBaoService>();
builder.Services.AddScoped<GiaoDichDinhKyService>();
builder.Services.AddScoped<AIAdvisorService>();
builder.Services.AddScoped<AIBudgetService>();
builder.Services.AddScoped<AnomalyDetectionService>();
builder.Services.AddScoped<RecurringTransactionJob>();
builder.Services.AddScoped<DebtNotificationJob>();
builder.Services.AddHostedService<SystemBackgroundService>();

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
