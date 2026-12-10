using CampusEvents.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using CampusEvents.Models;
using CampusEvents.Services;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.HttpLogging;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();


builder.Services.AddHttpLogging(options =>
{
    options.LoggingFields =
        Microsoft.AspNetCore.HttpLogging.HttpLoggingFields.RequestMethod |
        Microsoft.AspNetCore.HttpLogging.HttpLoggingFields.RequestPath |
        Microsoft.AspNetCore.HttpLogging.HttpLoggingFields.ResponseStatusCode;
});






builder.Services.AddRateLimiter(options =>
{
    options.AddFixedWindowLimiter(
        "account-post",
        limiterOptions =>
        {
            limiterOptions.PermitLimit = 10;
            limiterOptions.Window =
                TimeSpan.FromMinutes(1);

            limiterOptions.QueueLimit = 0;
        });
});

var configuredConnection =
	builder.Configuration["DATABASE_URL"]
	?? builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Set ConnectionStrings__DefaultConnection or DATABASE_URL to a PostgreSQL connection string.");

var connectionString = PostgresConnectionString.ToNpgsql(configuredConnection);








builder.Services.AddDbContext<ApplicationDbContext>(
    options => options.UseNpgsql(connectionString));

builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();


builder.Services.AddScoped<RegistrationService>();

builder.Services.AddSingleton<TimeProvider>(TimeProvider.System);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseHttpLogging();

app.UseRateLimiter();

app.UseAuthentication();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// Identity roles are required by authorization and organizer assignment in every
// environment. Development-only seeding left production without these rows.
using (var scope = app.Services.CreateScope())
{
    var roleManager =
        scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager =
        scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

    foreach (var roleName in new[] { "Administrator", "Organizer", "Participant" })
    {
        if (await roleManager.RoleExistsAsync(roleName))
        {
            continue;
        }

        var result = await roleManager.CreateAsync(new IdentityRole(roleName));

        // Another serverless instance may have created the role concurrently.
        if (!result.Succeeded && !await roleManager.RoleExistsAsync(roleName))
        {
            var errors = string.Join(", ", result.Errors.Select(error => error.Code));
            throw new InvalidOperationException(
                $"Could not initialize Identity role '{roleName}': {errors}");
        }
    }

    // Explicitly configured account bootstrap keeps production administration
    // available without granting management access to every signed-in user.
    var administratorEmail = builder.Configuration["ADMIN_EMAIL"];
    if (!string.IsNullOrWhiteSpace(administratorEmail))
    {
        var administrator = await userManager.FindByEmailAsync(administratorEmail);
        if (administrator is not null)
        {
            foreach (var roleName in new[] { "Administrator", "Organizer" })
            {
                if (await userManager.IsInRoleAsync(administrator, roleName))
                {
                    continue;
                }

                var result = await userManager.AddToRoleAsync(administrator, roleName);
                if (!result.Succeeded &&
                    !await userManager.IsInRoleAsync(administrator, roleName))
                {
                    var errors = string.Join(", ", result.Errors.Select(error => error.Code));
                    throw new InvalidOperationException(
                        $"Could not assign configured account to role '{roleName}': {errors}");
                }
            }

            if (!app.Environment.IsDevelopment())
            {
                var context =
                    scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var timeProvider =
                    scope.ServiceProvider.GetRequiredService<TimeProvider>();

                await DbInitializer.SeedProductionAsync(
                    context,
                    timeProvider,
                    administrator.Id);
            }
        }
    }
}

if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();

    var context =
        scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    var timeProvider =
        scope.ServiceProvider.GetRequiredService<TimeProvider>();

    await DbInitializer.SeedAsync(
        context,
        timeProvider);
}
app.Run();

public partial class Program { }

