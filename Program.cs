using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.Unicode;
using System.Threading.RateLimiting;
using DOAN_CLOUND.Models;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.WebEncoders;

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
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<Lang>();
builder.Services.AddSingleton<ProductImages>();
// Form đặt bàn, liên hệ ai cũng gửi được nên giới hạn theo địa chỉ IP
builder.Services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    o.AddPolicy("form", context => RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 10, Window = TimeSpan.FromMinutes(10), QueueLimit = 0 }));
});
// Giữ nguyên chữ tiếng Việt trong HTML thay vì đổi thành mã &#x...;
builder.Services.Configure<WebEncoderOptions>(o => o.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.All));
var keys = builder.Configuration["DataProtection:Path"];
if (!string.IsNullOrEmpty(keys))
    builder.Services.AddDataProtection().SetApplicationName("cafe").PersistKeysToFileSystem(new DirectoryInfo(keys));

var app = builder.Build();
Lang.Load(app.Environment.ContentRootPath);
app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
});
if (!app.Environment.IsDevelopment()) app.UseExceptionHandler("/loi");
app.UseStaticFiles();
var uploads = app.Configuration["Uploads:Path"];
if (!string.IsNullOrEmpty(uploads))
{
    Directory.CreateDirectory(uploads);
    app.UseStaticFiles(new StaticFileOptions { FileProvider = new PhysicalFileProvider(uploads), RequestPath = "/uploads" });
}
// Link trong giao diện gốc có đuôi .cshtml, ví dụ /Home/menu.cshtml
app.Use((context, next) =>
{
    var path = context.Request.Path.Value;
    if (path != null && path.EndsWith(".cshtml", StringComparison.OrdinalIgnoreCase))
        context.Request.Path = path[..^7];
    return next();
});
// Trang không có, yêu cầu sai: hiện trang báo lỗi có menu thay vì trang trắng. Không áp dụng cho ảnh, AJAX.
app.UseWhen(c => c.Request.Headers.Accept.ToString().Contains("text/html"),
    branch => branch.UseStatusCodePagesWithReExecute("/Home/Loi"));
app.UseRouting();
app.UseSession();
app.UseRateLimiter();

app.MapGet("/health", async (WebCafeDataContext db) =>
    await db.Database.CanConnectAsync() ? Results.Ok("ok") : Results.StatusCode(503));
app.MapGet("/lang/{code}", Lang.Switch);
app.Map("/loi", (Lang lang) => Results.Content(lang["Có lỗi xảy ra. Vui lòng quay lại sau."], "text/plain; charset=utf-8", statusCode: 500));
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
