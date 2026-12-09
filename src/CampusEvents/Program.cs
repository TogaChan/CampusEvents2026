using CampusEvents.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using CampusEvents.Models;
using CampusEvents.Services;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.HttpLogging;
using Npgsql;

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
    builder.Configuration.GetConnectionString("DefaultConnection")
    ?? builder.Configuration["DATABASE_URL"]
    ?? throw new InvalidOperationException(
        "Set ConnectionStrings__DefaultConnection or DATABASE_URL to a PostgreSQL connection string.");

var connectionString = ToNpgsqlConnectionString(configuredConnection);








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

if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();

    var context =
        scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    var timeProvider =
        scope.ServiceProvider.GetRequiredService<TimeProvider>();

    var roleManager =
        scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

    await DbInitializer.SeedAsync(
        context,
        timeProvider);

    var roles = new[]
    {
        "Administrator",
        "Organizer",
        "Participant"
    };

    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(
                new IdentityRole(role));
        }
    }
}
app.Run();

static string ToNpgsqlConnectionString(string connectionString)
{
	if (!Uri.TryCreate(connectionString, UriKind.Absolute, out var uri) ||
		(uri.Scheme != "postgres" && uri.Scheme != "postgresql"))
	{
		return connectionString;
	}

	var credentials = uri.UserInfo.Split(':', 2);
	var database = Uri.UnescapeDataString(uri.AbsolutePath.TrimStart('/'));
	if (credentials.Length != 2 ||
		string.IsNullOrWhiteSpace(uri.Host) ||
		string.IsNullOrWhiteSpace(database))
	{
		throw new InvalidOperationException(
			"DATABASE_URL must include a PostgreSQL username, password, host, and database.");
	}

	var builder = new NpgsqlConnectionStringBuilder
	{
		Host = uri.Host,
		Port = uri.IsDefaultPort ? 5432 : uri.Port,
		Database = database,
		Username = Uri.UnescapeDataString(credentials[0]),
		Password = Uri.UnescapeDataString(credentials[1]),
		SslMode = SslMode.VerifyFull
	};

	return builder.ConnectionString;
}
