using Microsoft.Data.SqlClient;

namespace MercurySchoolApi.Infrastructure.SqlServer;

/// <summary>
/// Creates SQL Server database connections.
/// </summary>
public interface ISqlConnectionFactory
{
	/// <summary>
	/// Creates a SQL Server connection.
	/// </summary>
	/// <returns>A new <see cref="SqlConnection"/> instance.</returns>
	SqlConnection CreateConnection();
}
