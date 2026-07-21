using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ParkingManagement.Web.Data;
using ParkingManagement.Web.Models;
using ParkingManagement.Web.Services;

// Cho phép Npgsql ánh xạ DateTime "Unspecified/Local" sang timestamp mà không ném lỗi
// (cần thiết vì các model đang dùng DateTime.Now thay vì DateTime.UtcNow).
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

var builder = WebApplication.CreateBuilder(args);

// Database - PostgreSQL
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Identity + phân quyền
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        options.Password.RequireDigit = true;
        options.Password.RequiredLength = 6;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequireUppercase = false;
        options.Password.RequireLowercase = false;
        options.User.RequireUniqueEmail = true;
        options.SignIn.RequireConfirmedAccount = false;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/tai-khoan/dang-nhap";
    options.AccessDeniedPath = "/tai-khoan/khong-co-quyen";
    options.ExpireTimeSpan = TimeSpan.FromDays(7);
    options.SlidingExpiration = true;
});

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireRole(RoleNames.Admin));
    options.AddPolicy("ManagerUp", policy => policy.RequireRole(RoleNames.Admin, RoleNames.Manager));
    options.AddPolicy("StaffUp", policy => policy.RequireRole(RoleNames.Admin, RoleNames.Manager, RoleNames.Staff));
});

// Services
builder.Services.AddScoped<CsvService>();
builder.Services.AddScoped<PdfService>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

// Seed roles + tài khoản + dữ liệu mẫu
using (var scope = app.Services.CreateScope())
{
    var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();
    var seedDemo = config.GetValue<bool>("SeedDemoData");
    await SeedData.InitializeAsync(scope.ServiceProvider, seedDemo);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Dashboard}/{action=Index}/{id?}");

app.Run();
