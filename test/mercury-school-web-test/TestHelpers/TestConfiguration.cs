using Microsoft.Extensions.Configuration;

namespace MercurySchoolWebTest.TestHelpers;

internal static class TestConfiguration
{
	public static IConfiguration CreateSqlServerConfiguration()
	{
		return new ConfigurationBuilder()
			.AddInMemoryCollection(new Dictionary<string, string?>
			{
				["SqlServer:DataSource"] = "127.0.0.1,1433",
				["SqlServer:InitialCatalog"] = "MercurySchool",
				["SqlServer:UserId"] = "api_login",
				["SqlServer:Encrypt"] = "true",
				["SqlServer:TrustServerCertificate"] = "true",
				["SqlServer:ConnectTimeout"] = "30"
			})
			.AddUserSecrets<Program>(optional: true)
			.AddEnvironmentVariables()
			.Build();
	}
}
