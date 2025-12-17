using Microsoft.EntityFrameworkCore;
using SalarioPlus.Models;
using SalarioPlus.Services;
using System.IO;
using QuestPDF.Infrastructure;

QuestPDF.Settings.License = LicenseType.Community;

var builder = WebApplication.CreateBuilder(args);

// ===================== App_Data (para |DataDirectory|) =====================
var dataDirectory = Path.Combine(builder.Environment.ContentRootPath, "App_Data");
if (!Directory.Exists(dataDirectory))
{
    Directory.CreateDirectory(dataDirectory);
}
AppDomain.CurrentDomain.SetData("DataDirectory", dataDirectory);

// ===================== DB CONTEXT =====================
builder.Services.AddDbContext<BdSalarioplusContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ===================== MVC =====================
builder.Services.AddControllersWithViews();

// ===================== HTTP CONTEXT =====================
builder.Services.AddHttpContextAccessor();

// ===================== SESSION =====================
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(8);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// ===================== EMAIL (SMTP) =====================
builder.Services.Configure<SmtpSettings>(builder.Configuration.GetSection("Smtp"));
builder.Services.AddScoped<IEmailService, EmailService>();

// ===================== OTROS SERVICIOS =====================

builder.Services.AddScoped<SalarioPlus.Services.PasswordService>();

builder.Services.AddScoped<PasswordService>();

var app = builder.Build();

// ===================== MIDDLEWARE =====================
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();       // ? antes de usar controllers que lean Session
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
