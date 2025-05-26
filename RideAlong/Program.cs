using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using RideAlong.Logic.Services;
using RideAlong.Logic.IRepositories;
using RideAlong.Data.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using RideAlong.Data;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromDays(30);
    });

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"),
    b => b.MigrationsAssembly("RideAlong.Data")));

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IMessageRepository, MessageRepository>();
builder.Services.AddScoped<IContactRepository, ContactRepository>();
builder.Services.AddScoped<IFestivalRepository, FestivalRepository>();
builder.Services.AddScoped<IRideRepository, RideRepository>();
builder.Services.AddScoped<IFileService, FileService>();
builder.Services.AddScoped<IPostRepository, PostRepository>();
builder.Services.AddScoped<IAddressRepository, AddressRepository>();

builder.Services.AddSingleton<string>("Server=mssqlstud.fhict.local;User Id=dbi548224_capgemdb;Password=CapgemDB1;TrustServerCertificate=True;");
builder.Services.AddSingleton(builder.Configuration.GetSection("GoogleMapsApi"));
// Register services 
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<MessagingService>();
builder.Services.AddScoped<FestivalService>();
builder.Services.AddScoped<RideService>();
builder.Services.AddScoped<JWTService>();
builder.Services.AddScoped<PostService>();
builder.Services.AddScoped<AddressService>();
builder.Services.AddScoped<FileService>();

//builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
//    .AddCookie(options =>
//    {
//        options.LoginPath = "/Auth/Login";
//        options.LogoutPath = "/Auth/Logout";
//        options.Cookie.HttpOnly = true;
//        options.ExpireTimeSpan = TimeSpan.FromHours(1);
//        options.SlidingExpiration = true;
//    });
var app = builder.Build();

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
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

// "GoogleMapsApi": {
//"ApiKey": "YOUR_API_KEY_HERE"
//  },