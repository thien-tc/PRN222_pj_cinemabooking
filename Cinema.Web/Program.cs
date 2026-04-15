

using Cinema.Application.Interfaces;
using Cinema.Application.Services;
using Cinema.Core.DomainServices;
using Cinema.Core.Interfaces.Repositories;
using Cinema.Infrastructure.Data;
using Cinema.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;
using Cinema.Core.Interfaces.Services;
using Microsoft.AspNetCore.Authentication.Google;
using Cinema.Infrastructure.Hubs;
using Cinema.Infrastructure.ExternalService;
using Cinema.Web.BackgroundsService;
using Cinema.Core.Settings;


var builder = WebApplication.CreateBuilder(args);


builder.Services.AddRazorPages();

// cấu hình database
builder.Services.AddDbContext<CinemaBookingDBContext>(opt =>
        opt.UseSqlServer(builder.Configuration.GetConnectionString("CinemaBookingDB")));

// đăng ký Repository Pattern (UnitOfWork)
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// đăng ký Domain Service
builder.Services.AddScoped<IMovieService, MovieService>();
builder.Services.AddScoped<IBookingService, BookingService>();
builder.Services.AddScoped<IAuthService, AuthService>();


// đăng ký Application Service
builder.Services.AddScoped<IAPPMovieService, APPMovieService>();
builder.Services.AddScoped<IAPPBookingService, APPBookingService>();
builder.Services.AddScoped<IAPPAuthService, APPAuthService>();

//Đăng ký phân quyền
builder.Services.AddAuthorization(option =>
{
    option.AddPolicy("CustomerOnly", policy => policy.RequireRole("Customer"));
});

// đăng ký Cookie và google
builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = GoogleDefaults.AuthenticationScheme;
}).AddCookie(opt =>
{
    opt.LoginPath = "/Auth/Login";
    opt.AccessDeniedPath = "/Auth/Login";
}).AddGoogle(opt =>
{
    opt.ClientId = builder.Configuration["Authentication:Google:ClientId"];
    opt.ClientSecret = builder.Configuration["Authentication:Google:ClientSecret"];

    opt.Scope.Add("email");
    opt.Scope.Add("profile");
});

// add external service
builder.Services.AddScoped<IRealtimeService, SignalRRealtimeService>();
builder.Services.AddScoped<IVietQRService, VietQRService>();
builder.Services.AddScoped<IQRCodeService, QRCodeService>();

builder.Services.AddScoped<SePayWebHookService>();

builder.Services.AddSignalR();
builder.Services.AddHostedService<SeatHoldCleanupService>();
builder.Services.AddHostedService<BookingCleanUpService>();

// setting cloudinary

builder.Services.Configure<CloudinarySettings>(builder.Configuration.GetSection("CloudinarySettings"));

// Session de luu nhung temp data
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// httpContext
builder.Services.AddHttpContextAccessor();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
    app.UseHttpsRedirection();
}
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapHub<SeatHub>("/seatHub");
app.MapHub<NotificationHub>("/notificationHub");
app.MapPost("/api/sepay-webhook", async(HttpContext context, IConfiguration config, SePayWebHookService webHookService) =>
{
    var expectedKey = config["SePay:ApiKey"];
    var authHeader = context.Request.Headers["Authorization"].ToString();
    if (authHeader != $"Apikey {expectedKey}") return Results.Unauthorized();

    using var reader = new StreamReader(context.Request.Body);

    var body = await reader.ReadToEndAsync();
    var root = System.Text.Json.JsonDocument.Parse(body).RootElement;

    await webHookService.ProcessTransactionAsync(
           root.GetProperty("content").GetString() ?? "",
           root.GetProperty("transferType").GetString() ?? "",
           root.GetProperty("transferAmount").GetDecimal()
    );
    return Results.Ok(new {success = true});
});
app.MapRazorPages();

app.Run();
