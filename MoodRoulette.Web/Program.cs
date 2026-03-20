using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MoodRoulette.Application;
using MoodRoulette.Domain.Entities;
using MoodRoulette.Infrastructure;
using MoodRoulette.Infrastructure.Data;
using MoodRoulette.Infrastructure.Data.Seed;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.AddConsole();

var services = builder.Services;

services
    .AddApplication()
    .AddInfrastructure(builder.Configuration);

services.AddControllersWithViews();

services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = ".AspNetCore.Cookies";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Lax;

        options.LoginPath = "/Auth/Login";
        options.LogoutPath = "/Auth/Logout";
        options.AccessDeniedPath = "/Auth/AccessDenied";

        options.ExpireTimeSpan = TimeSpan.FromHours(1);
        options.SlidingExpiration = true;
    });
services.AddAuthorization();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

using (var scope = app.Services.CreateScope())
{
    var services1 = scope.ServiceProvider;
    try
    {
        var context = services1.GetRequiredService<AppDbContext>();
        var passwordHasher = services1.GetRequiredService<IPasswordHasher<User>>();

        await context.Database.MigrateAsync();

        var seeder = new DataSeeder(context, passwordHasher);
        await seeder.SeedAsync();
    }
    catch (Exception ex)
    {
        var logger = services1.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while seeding the database.");
    }
}

app.Run();