using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using SqlServerConfiguration = MercurySchoolApi.Configuration.SqlServer;

namespace MercurySchoolApi.Infrastructure.SqlServer;

/// <inheritdoc />
public sealed class SqlConnectionFactory(IConfiguration configuration) : ISqlConnectionFactory
{
	public SqlConnection CreateConnection() => new(GetSqlConnectionString());

	/// <summary>
	/// Retrieves and validates the SQL Server configuration.
	/// </summary>
	/// <returns>The configured SQL Server connection settings.</returns>
	/// <exception cref="InvalidOperationException">Thrown when the SQL Server configuration section or a required setting is missing.</exception>
	private SqlServerConfiguration GetSqlServerConfiguration()
	{
		var sqlServerSection = configuration.GetSection("SqlServer");
		if (!sqlServerSection.Exists())
		{
			throw new InvalidOperationException("SqlServer configuration section is missing.");
		}

		return new SqlServerConfiguration
		{
			DataSource = sqlServerSection["DataSource"]
				?? throw new InvalidOperationException("SqlServer:DataSource is not configured."),
			InitialCatalog = sqlServerSection["InitialCatalog"]
				?? throw new InvalidOperationException("SqlServer:InitialCatalog is not configured."),
			UserId = sqlServerSection["UserId"]
				?? throw new InvalidOperationException("SqlServer:UserId is not configured."),
			Password = sqlServerSection["Password"]
				?? throw new InvalidOperationException("SqlServer:Password is not configured."),
			Encrypt = bool.Parse(sqlServerSection["Encrypt"] ?? "true"),
			TrustServerCertificate = bool.Parse(sqlServerSection["TrustServerCertificate"] ?? "true"),
			ConnectTimeout = int.Parse(sqlServerSection["ConnectTimeout"] ?? "30")
		};
	}

	/// <summary>
	/// Gets the SQL Server connection string.
	/// </summary>
	/// <returns>A connection string constructed from the SQL Server configuration.</returns>
	private string GetSqlConnectionString()
	{
		var sqlServer = GetSqlServerConfiguration();

		var connectionStringBuilder = new SqlConnectionStringBuilder
		{
			DataSource = sqlServer.DataSource,
			InitialCatalog = sqlServer.InitialCatalog,
			UserID = sqlServer.UserId,
			Password = sqlServer.Password,
			Encrypt = sqlServer.Encrypt,
			TrustServerCertificate = sqlServer.TrustServerCertificate,
			ConnectTimeout = sqlServer.ConnectTimeout
		};

		return connectionStringBuilder.ConnectionString;
	}
}