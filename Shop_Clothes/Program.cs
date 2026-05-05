using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Shop_Clothes;
using Shop_Clothes.Helpers;
using Shop_Clothes.Middlewares;
using Shop_Clothes.Models;
using Shop_Clothes.Services;


var builder = WebApplication.CreateBuilder(args);
// load config trước
builder.Configuration
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddEnvironmentVariables();

// 1. Add services to the container
builder.Services.AddControllersWithViews();

// 2. Cấu hình DbContext
builder.Services.AddDbContext<Shop_clothesContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
           .EnableSensitiveDataLogging()
           .LogTo(Console.WriteLine, LogLevel.Information)
);
builder.Services.Configure<VnpayConfig>(builder.Configuration.GetSection("VnPay"));
// In ra cấu hình VNPAY để tránh bị override mà không biết
var vnpSection = builder.Configuration.GetSection("VnPay");
var tmn = vnpSection["TmnCode"];
var secret = vnpSection["HashSecret"];
Console.WriteLine($"[VNPAY CONFIG] TmnCode={tmn}; HashSecretLen={(secret ?? "").Trim().Length}");

// ✅ Bây giờ mới cấu hình Email
builder.Services.Configure<EmailSettings>(
    builder.Configuration.GetSection("EmailSettings"));
builder.Services.AddTransient<EmailService>();
// 3. Cấu hình Identity
builder.Services.AddIdentity<AppUser, IdentityRole>()
    .AddEntityFrameworkStores<Shop_clothesContext>()
    .AddDefaultTokenProviders();

// 4. Cấu hình Cookie
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Logon/Index";
    options.LogoutPath = "/Logon/Logout";
    options.AccessDeniedPath = "/Logon/AccessDenied";
    options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
    options.SlidingExpiration = true;
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// 5. Phân quyền bằng policy (tuỳ chọn)
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
    options.AddPolicy("CustomerOnly", policy => policy.RequireRole("Customer"));
});

// 6. Cấu hình Session
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// 7. Configure Middleware
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseMiddleware<VisitorLoggingMiddleware>();
app.UseAuthentication();  // Xác thực
app.UseAuthorization();   // Phân quyền

app.UseSession();         // Kích hoạt session (sau UseRouting, trước endpoint)


// 8. Cấu hình định tuyến
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
