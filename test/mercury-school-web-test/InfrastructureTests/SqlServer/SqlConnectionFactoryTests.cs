using FluentAssertions;
using MercurySchoolApi.Infrastructure.SqlServer;
using MercurySchoolWebTest.TestHelpers;

namespace MercurySchoolWebTest.InfrastructureTests.SqlServer;

public class SqlConnectionFactoryTests
{
	[Fact(DisplayName = "SqlConnectionFactory should create a valid SQL connection")]
	public void CreateConnection_ShouldReturnValidSqlConnection()
	{
		// Arrange
		var configuration = TestConfiguration.CreateSqlServerConfiguration();
		var connectionFactory = new SqlConnectionFactory(configuration);

		// Act
		var connection = connectionFactory.CreateConnection();

		// Assert
		connection.Should().NotBeNull();
	}
}