using Npgsql;

namespace CampusEvents.Data;

internal static class PostgresConnectionString
{
	public static string ToNpgsql(string connectionString)
	{
		var value = Normalize(connectionString);
		if (!Uri.TryCreate(value, UriKind.Absolute, out var uri) ||
			(uri.Scheme != "postgres" && uri.Scheme != "postgresql"))
		{
			return value;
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

	private static string Normalize(string value)
	{
		value = value.Trim();
		if (value.StartsWith("export ", StringComparison.OrdinalIgnoreCase))
		{
			value = value[7..].TrimStart();
		}

		if (value.StartsWith("DATABASE_URL=", StringComparison.OrdinalIgnoreCase))
		{
			value = value[(value.IndexOf('=') + 1)..].Trim();
		}

		if (value.StartsWith("psql ", StringComparison.OrdinalIgnoreCase))
		{
			var uriStart = value.IndexOf("postgres", StringComparison.OrdinalIgnoreCase);
			if (uriStart >= 0)
			{
				value = value[uriStart..].Trim().TrimEnd('\'', '"');
			}
		}

		if (value.Length >= 2 &&
			((value[0] == '\'' && value[^1] == '\'') ||
			 (value[0] == '"' && value[^1] == '"')))
		{
			value = value[1..^1].Trim();
		}

		return value;
	}
}
