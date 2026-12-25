using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileSystemGlobbing.Internal.Patterns;
using NToastNotify;
using YoutubeBlog.Data.Context;
using YoutubeBlog.Data.Extensions;
using YoutubeBlog.Entity.Entities;
using YoutubeBlog.Service.Describers;
using YoutubeBlog.Service.Extensions;
using YoutubeBlog.Service.Helpers.Mails;
using YoutubeBlog.Web.Filters.ArticleVisitors;
using YoutubeBlog.Web.Filters.Exceptions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.LoadDataLayerExtension(builder.Configuration);
builder.Services.LoadServiceLayerExtension();

builder.Services.AddControllersWithViews(options =>
{
    // Non-nullable alanlara eklenen gizli [Required]'ı kapat
    options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;

    // Model binding hata mesajlarını Türkçeleştir
    options.ModelBindingMessageProvider.SetValueMustNotBeNullAccessor(
        _ => "Bu alan boş bırakılamaz.");

    options.ModelBindingMessageProvider.SetAttemptedValueIsInvalidAccessor(
        (value, field) => "Geçerli bir değer seçiniz.");

    options.ModelBindingMessageProvider.SetValueIsInvalidAccessor(
        _ => "Geçersiz değer.");

    options.ModelBindingMessageProvider.SetMissingBindRequiredValueAccessor(
        field => "Bu alan zorunludur.");
    options.Filters.Add<ArticleVisitorFilter>();
    options.Filters.Add<UnauthorizedExceptionFilter>();

}).AddRazorRuntimeCompilation().AddNToastNotifyToastr(new NToastNotify.ToastrOptions
{
    PositionClass = ToastPositions.TopRight,
    TimeOut = 4000,
    ProgressBar = true,
    CloseButton = true,
    Title = "Başarılı"
    
});

builder.Services.AddDbContext<AppDbContext>(opt => opt.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<AppUser,AppRole>(opt =>
{
    opt.Password.RequireDigit = true;
    opt.Password.RequireLowercase = true;
    opt.Password.RequireUppercase = true;
    opt.Password.RequireNonAlphanumeric = false;
    opt.Password.RequiredLength = 6;
    opt.SignIn.RequireConfirmedEmail = true;
}).AddRoleManager<RoleManager<AppRole>>()
  .AddErrorDescriber<CustomIdentityErrorDescriber>()
  .AddEntityFrameworkStores<AppDbContext>()
  .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(config =>
{
    config.LoginPath = new PathString("/Admin/Auth/Login");
    config.LogoutPath = new PathString("/Admin/Auth/Logout");
    config.Cookie = new CookieBuilder
    {
        Name = "YoutubeBlog",
        HttpOnly = true,
        SameSite = SameSiteMode.Strict,
        SecurePolicy = CookieSecurePolicy.SameAsRequest // Always use HTTPS for the cookie if the request is HTTPS
    };
    config.SlidingExpiration = true;
    config.ExpireTimeSpan = TimeSpan.FromDays(7); // Set the cookie expiration time to 7 dayss
    config.AccessDeniedPath = new PathString("/Admin/Auth/AccessDenied");
});

builder.Services.Configure<MailSettings>(builder.Configuration.GetSection("MailSettings"));

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
    var user = await userManager.FindByEmailAsync("admin@example.com");
    if (user != null)
    {
        var token = await userManager.GeneratePasswordResetTokenAsync(user);
        var resetResult = await userManager.ResetPasswordAsync(user, token, "Admin123!");
        if (!resetResult.Succeeded)
        {
            throw new Exception(string.Join(" | ", resetResult.Errors.Select(e => e.Description)));
        }
    }
}


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseSession();
app.UseRouting();

app.UseNToastNotify();
app.UseAuthentication();

app.UseAuthorization();

app.MapStaticAssets();

app.MapAreaControllerRoute(
	name: "Admin",
	areaName: "Admin",
	pattern: "Admin/{controller=Home}/{action=Index}/{id?}");

app.MapDefaultControllerRoute();

app.Run();
