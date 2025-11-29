using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.CodeAnalysis.Options;
using Microsoft.EntityFrameworkCore;
using razorweb.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOptions();
builder.Services.Configure<MailSettings>(builder.Configuration.GetSection("MailSettings"));
builder.Services.AddSingleton<IEmailSender, SendMailService>();

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddDbContext<MyBlogContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("MyBlogContext")));  


// Identity
builder.Services.AddIdentity<AppUser, IdentityRole>()
    .AddEntityFrameworkStores<MyBlogContext>()
    .AddDefaultTokenProviders();

// builder.Services.AddDefaultIdentity<AppUser>()
//     .AddEntityFrameworkStores<MyBlogContext>()
//     .AddDefaultTokenProviders()
//     .AddDefaultUI();

builder.Services.Configure<IdentityOptions>(options =>
{
    // Password settings
    options.Password.RequireDigit = true; // Số
    options.Password.RequireLowercase = true; // Chữ thường
    options.Password.RequireNonAlphanumeric = false; // Ký tự đặc biệt
    options.Password.RequireUppercase = true; // Chữ hoa
    options.Password.RequiredLength = 6; // Độ dài tối thiểu
    options.Password.RequiredUniqueChars = 1; // Số ký tự khác nhau

    // Lockout settings
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);  // Thời gian khóa
    options.Lockout.MaxFailedAccessAttempts = 3; // Số lần đăng nhập thất bại tối đa
    options.Lockout.AllowedForNewUsers = true; // Cho phép khóa tài khoản mới

    // User settings
    options.User.AllowedUserNameCharacters =
    "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";
    options.User.RequireUniqueEmail = true; // Email phải duy nhất

    // SignIn settings
    options.SignIn.RequireConfirmedEmail = true; // Yêu cầu xác nhận email
    options.SignIn.RequireConfirmedPhoneNumber = false; // Yêu cầu xác nhận số điện thoại
    options.SignIn.RequireConfirmedAccount = true; // Yêu cầu xác nhận tài khoản
});

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/login/";
    options.LogoutPath = "/logout/";
    options.AccessDeniedPath = "/khongduoctruycap.html";
}); 

builder.Services.AddAuthentication()
    .AddGoogle(options =>
    {
        var googleConfig = builder.Configuration.GetSection("Authentication:Google");
        options.ClientId = googleConfig["ClientId"] ?? "";
        options.ClientSecret = googleConfig["ClientSecret"] ?? "";
        // http://localhost:5052/signin-google
        options.CallbackPath = "/dang-nhap-tu-google";
    })
    .AddFacebook(Options =>
    {
        var facebookConfig = builder.Configuration.GetSection("Authentication:Facebook");
        Options.AppId = facebookConfig["AppId"] ?? "";
        Options.AppSecret = facebookConfig["AppSecret"] ?? "";
        // http://localhost:5052/signin-facebook
        Options.CallbackPath = "/dang-nhap-tu-facebook";
    })
    // .AddTwitter()
    // .AddMicrosoftAccount()
    ;

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();


app.Run();

/* 
 CREATE, READ, UPDATE, DELETE (CRUD)

 dotnet aspnet-codegenerator razorpage -m razorweb.Models.Article -dc razorweb.Models.MyBlogContext -udl -outDir Pages/Blog --referenceScriptLibraries
 
 Identity: 
    - Authentication: Xác định danh tính -> Login, Register, Logout
    - Authorization: Xác định quyền truy cập -> Role, Policy
    - Quản lý người dùng: User Management
    - Quản lý vai trò: Role Management

 /Identity/Account/Login
 /Identity/Account/Manage



 dotnet aspnet-codegenerator identity -dc razorweb.Models.MyBlogContext 


 CallbackPath: 
 http://localhost:5052/dang-nhap-tu-google

 */