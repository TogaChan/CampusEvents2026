using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace CampusEvents.Data;

/// <summary>
/// Allows EF tooling to generate migration scripts without requiring a live database.
/// Database update commands still require an explicitly configured connection string.
/// </summary>
public sealed class ApplicationDbContextFactory
	: IDesignTimeDbContextFactory<ApplicationDbContext>
{
	public ApplicationDbContext CreateDbContext(string[] args)
	{
		var configuration = new ConfigurationBuilder()
			.AddUserSecrets<ApplicationDbContextFactory>(optional: true)
			.AddEnvironmentVariables()
			.Build();

		var configuredConnection =
			configuration["DATABASE_URL"]
			?? configuration.GetConnectionString("DefaultConnection");

		var connectionString = string.IsNullOrWhiteSpace(configuredConnection)
			? "Host=localhost;Port=5432;Database=CampusEvents;Username=postgres;Password=not-used;SSL Mode=Disable"
			: PostgresConnectionString.ToNpgsql(configuredConnection);

		var options = new DbContextOptionsBuilder<ApplicationDbContext>()
			.UseNpgsql(connectionString)
			.Options;

		return new ApplicationDbContext(options);
	}
}
