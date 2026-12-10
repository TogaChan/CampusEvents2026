using CampusEvents.Data;
using Npgsql;

namespace CampusEvents.Tests;

public class PostgresConnectionStringTests
{
	[Theory]
	[InlineData("postgresql://neondb_owner:npg_example@ep-round-river-pooler.c-12.us-east-1.aws.neon.tech/neondb?sslmode=require&channel_binding=require")]
	[InlineData("DATABASE_URL=\"postgresql://neondb_owner:npg_example@ep-round-river-pooler.c-12.us-east-1.aws.neon.tech/neondb?sslmode=require&channel_binding=require\"")]
	[InlineData("psql 'postgresql://neondb_owner:npg_example@ep-round-river-pooler.c-12.us-east-1.aws.neon.tech/neondb?sslmode=require&channel_binding=require'")]
	public void ToNpgsql_ConvertsNeonUriVariants(string input)
	{
		var result = PostgresConnectionString.ToNpgsql(input);
		var parsed = new NpgsqlConnectionStringBuilder(result);

		Assert.Contains("Host=ep-round-river-pooler.c-12.us-east-1.aws.neon.tech", result);
		Assert.Contains("Port=5432", result);
		Assert.Contains("Database=neondb", result);
		Assert.Contains("Username=neondb_owner", result);
		Assert.Contains("SSL Mode=VerifyFull", result);
		Assert.DoesNotContain("postgresql://", result);
		Assert.Equal("ep-round-river-pooler.c-12.us-east-1.aws.neon.tech", parsed.Host);
		Assert.Equal("neondb", parsed.Database);
	}
}
