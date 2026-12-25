using System.Globalization;
using DOAN_CLOUND.Models;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

// Số và ngày hiển thị giống nhau trên Windows lẫn Linux
CultureInfo.DefaultThreadCurrentCulture = CultureInfo.DefaultThreadCurrentUICulture = new CultureInfo("en-US");

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews()
    .AddJsonOptions(o => o.JsonSerializerOptions.PropertyNamingPolicy = null);
builder.Services.AddDbContext<WebCafeDataContext>(o =>
    o.UseSqlServer(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddSingleton<IPasswordHasher<USER>, PasswordHasher<USER>>();
builder.Services.AddHttpClient("weather", c => c.Timeout = TimeSpan.FromSeconds(10));
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(o =>
{
    o.IdleTimeout = TimeSpan.FromMinutes(30);
    o.Cookie.Name = "cafe.session";
    o.Cookie.HttpOnly = true;
    o.Cookie.IsEssential = true;
    o.Cookie.SameSite = SameSiteMode.Lax;
});
var keys = builder.Configuration["DataProtection:Path"];
if (!string.IsNullOrEmpty(keys))
    builder.Services.AddDataProtection().SetApplicationName("cafe").PersistKeysToFileSystem(new DirectoryInfo(keys));

var app = builder.Build();
app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
});
if (!app.Environment.IsDevelopment()) app.UseExceptionHandler("/loi");
app.UseStaticFiles();
// Link trong giao diện gốc có đuôi .cshtml, ví dụ /Home/menu.cshtml
app.Use((context, next) =>
{
    var path = context.Request.Path.Value;
    if (path != null && path.EndsWith(".cshtml", StringComparison.OrdinalIgnoreCase))
        context.Request.Path = path[..^7];
    return next();
});
app.UseRouting();
app.UseSession();

app.MapGet("/health", async (WebCafeDataContext db) =>
    await db.Database.CanConnectAsync() ? Results.Ok("ok") : Results.StatusCode(503));
app.Map("/loi", () => Results.Content("Có lỗi xảy ra. Vui lòng quay lại sau.", "text/plain; charset=utf-8", statusCode: 500));
app.MapControllerRoute("Default", "{controller=Home}/{action=index}/{id?}");

await AdminSeeder.Run(app);
app.Run();

static class AdminSeeder
{
    /// <summary>Tạo tài khoản quản lý từ biến môi trường Admin__Username, Admin__Password (chỉ khi chưa có).</summary>
    public static async Task Run(WebApplication app)
    {
        var name = app.Configuration["Admin:Username"];
        var pass = app.Configuration["Admin:Password"];
        if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(pass)) return;
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<WebCafeDataContext>();
        if (await db.USERs.AnyAsync(u => u.USERNAME == name)) return;
        var user = new USER { USERNAME = name, HOTEN = "Quản lý", CHUCVU = "Quản lý", ROLE = "ADMIN" };
        user.PASSWORD = scope.ServiceProvider.GetRequiredService<IPasswordHasher<USER>>().HashPassword(user, pass);
        db.USERs.Add(user);
        await db.SaveChangesAsync();
    }
}
