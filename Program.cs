using Microsoft.EntityFrameworkCore;
using SaleManagementCore.Models;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
// Đăng ký dịch vụ Authentication bằng Cookie
builder.Services.AddAuthentication("MyCookieAuth").AddCookie("MyCookieAuth", options =>
{
    options.Cookie.Name = "SaleManagerCookie";
    options.LoginPath = "/Account/Login"; // Đường dẫn khi chưa đăng nhập
    options.AccessDeniedPath = "/AccessDenied";
});
builder.Services.AddDbContext<SaleManagementContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("SaleManagementDBConnectionString")));
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
