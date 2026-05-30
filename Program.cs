using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.EntityFrameworkCore;
using RestaurantApp.Data;
using RestaurantApp.Data.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Components.Authorization;
using RestaurantApp.Data.Models;
using RestaurantApp.Hubs;
using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Serilog; // **أضف هذا الـ using**

var builder = WebApplication.CreateBuilder(args);

// تهيئة Serilog قبل إضافة الخدمات الأخرى
builder.Host.UseSerilog((context, services, configuration) => configuration
    .ReadFrom.Configuration(context.Configuration) // قراءة الإعدادات من appsettings.json
    .ReadFrom.Services(services)
    .Enrich.FromLogContext()
    .WriteTo.Console() // لكتابة السجلات في الكونسول (اختياري، جيد للتطوير)
    .WriteTo.File("logs/app-log-.txt", rollingInterval: RollingInterval.Day) // لكتابة السجلات في ملف يومي
                                                                             // يمكنك إضافة المزيد من الـ sinks هنا إذا احتجت
);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();
builder.Services.AddSignalR();

// Configure DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register services
builder.Services.AddScoped<IMenuService, MenuService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<ITableService, TableService>();
builder.Services.AddScoped<ISalesReportService, SalesReportService>();
builder.Services.AddScoped<IFileUploadService, FileUploadService>();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "RestaurantApp.Auth";
        options.LoginPath = "/login";
        options.LogoutPath = "/logout";
        options.AccessDeniedPath = "/access-denied";
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
    options.AddPolicy("WaiterOnly", policy => policy.RequireRole("Waiter"));
    options.AddPolicy("CashierOnly", policy => policy.RequireRole("Cashier"));
    options.AddPolicy("KitchenOnly", policy => policy.RequireRole("Kitchen"));
});

builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthStateProvider>();
builder.Services.AddScoped<IUserService, UserService>();


builder.Services.AddHttpContextAccessor();


var app = builder.Build();

// Configure the HTTP request pipeline.
// استخدام Serilog لـ Request Logging (اختياري، لكن مفيد)
app.UseSerilogRequestLogging();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();


app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapBlazorHub();
app.MapHub<OrderHub>("/orderHub");
app.MapFallbackToPage("/_Host");

await SeedData.SeedUsers(app.Services);

app.Run();

// بقية كلاس SeedData
public static class SeedData
{
    public static async Task SeedUsers(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var userService = scope.ServiceProvider.GetRequiredService<IUserService>();

        var adminUserExists = await userService.GetUserByUsernameAsync("admin");
        if (adminUserExists != null)
        {
            Console.WriteLine("مستخدم المدير موجود بالفعل. تخطي تهيئة المستخدمين.");
            return;
        }

        var usersToSeed = new List<AppUser>
        {
            new AppUser { Username = "admin", PasswordHash = "admin123", Role = "Admin" },
            new AppUser { Username = "waiter", PasswordHash = "admin123", Role = "Waiter" },
            new AppUser { Username = "cashier", PasswordHash = "admin123", Role = "Cashier" },
            new AppUser { Username = "kitchen", PasswordHash = "admin123", Role = "Kitchen" }
        };

        foreach (var user in usersToSeed)
        {
            await userService.CreateUserAsync(user);
            Console.WriteLine($"تم إنشاء المستخدم '{user.Username}' بالدور '{user.Role}'.");
        }
    }
}