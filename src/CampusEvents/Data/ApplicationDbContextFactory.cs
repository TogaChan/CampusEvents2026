using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using Npgsql;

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
			configuration.GetConnectionString("DefaultConnection")
			?? configuration["DATABASE_URL"];

		var connectionString = string.IsNullOrWhiteSpace(configuredConnection)
			? "Host=localhost;Port=5432;Database=CampusEvents;Username=postgres;Password=not-used;SSL Mode=Disable"
			: ToNpgsqlConnectionString(configuredConnection);

		var options = new DbContextOptionsBuilder<ApplicationDbContext>()
			.UseNpgsql(connectionString)
			.Options;

		return new ApplicationDbContext(options);
	}

	private static string ToNpgsqlConnectionString(string connectionString)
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
}
