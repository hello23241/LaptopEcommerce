using Microsoft.EntityFrameworkCore;
using LaptopEcommerceAndMore.Data;
using LaptopEcommerceAndMore.Services;
using LaptopEcommerceAndMore.Interfaces;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var mvcBuilder = builder.Services.AddControllersWithViews();
mvcBuilder.AddViewComponentsAsServices();
builder.Services.AddRazorPages(options =>
{
    options.Conventions.AllowAnonymousToPage("/Cart");
    options.Conventions.AuthorizeFolder("/Admin", "AdminPanelAccess");
});

builder.Services.AddScoped<IDataService, DataService>();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
builder.Services.AddScoped<ICartService, CartService>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IHeaderBadgeService, HeaderBadgeService>();
builder.Services.AddScoped<ICompareService, CompareService>();
builder.Services.AddSingleton<IPasswordHasher, PasswordHasher>();
builder.Services.AddSingleton<IEncryptionService, EncryptionService>();
builder.Services.AddTransient<IEmailService, EmailService>();
builder.Services.AddHttpClient<ICurrencyService, CurrencyService>();

builder.Services.AddAuthentication(Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);

        options.Cookie.Path = "/";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    });
// --- ĐỊNH NGHĨA LUẬT PHÂN TẦNG QUYỀN HẠN ---
builder.Services.AddAuthorization(options =>
{
    // 1. Luật vào cửa Admin Panel: Phải thuộc 1 trong 3 nhóm quyền này
    options.AddPolicy("AdminPanelAccess", policy =>
        policy.RequireRole("Admin", "WarehouseStaff", "OrderManager"));

    // 2. Các luật riêng biệt để chặn trang con (nếu sau này cần dùng)
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
    options.AddPolicy("WarehouseOnly", policy => policy.RequireRole("Admin", "WarehouseStaff"));
    options.AddPolicy("OrderOnly", policy => policy.RequireRole("Admin", "OrderManager"));
});
var app = builder.Build();

// --- 3. SEED DATA INITIALIZATION ---
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        var env = services.GetRequiredService<IWebHostEnvironment>();
        DbInitializer.Initialize(context, env);
    }
    catch (Exception ex)
    {
        var message = ex.InnerException?.Message ?? ex.Message;
        Console.WriteLine("SEED ERROR: " + message);
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}


app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseCookiePolicy();
app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Product}/{action=Index}/{id?}");

app.MapControllers();
app.MapRazorPages();

app.Run();