using MercurySchoolApi.Contracts.Pagination;
using MercurySchoolApi.Infrastructure.SqlServer;
using MercurySchoolApi.Models.Entities;
using System.Data;

namespace MercurySchoolApi.Repositories;

/// <inheritdoc />
public sealed class PersonRepository(ISqlConnectionFactory sqlConnectionFactory) : IPersonRepository
{
	/// <inheritdoc />
	public async Task<PagedResponse<Person>> GetPeopleAsync(int pageNumber, int pageSize)
	{
		throw new NotImplementedException("Person listing persistence has not been implemented.");
	}

	/// <inheritdoc />
	public async Task<Person> CreatePersonAsync(string firstName, string? middleName, string lastName)
	{
		await using var connection = sqlConnectionFactory.CreateConnection();
		await using var command = connection.CreateCommand();

		command.CommandType = CommandType.StoredProcedure;
		command.CommandText = "api.CreatePerson";
		command.Parameters.AddWithValue("@FirstName", firstName);
		command.Parameters.AddWithValue("@LastName", lastName);

		var middleNameParameter = command.Parameters.Add("@MiddleName", SqlDbType.NVarChar, 64);

		middleNameParameter.Value = middleName is null
			? DBNull.Value
			: middleName;

		await connection.OpenAsync();
		await using var reader = await command.ExecuteReaderAsync();

		if (await reader.ReadAsync())
		{
			var id = reader.GetGuid(reader.GetOrdinal("Id"));
			return new Person(id, firstName, middleName, lastName);
		}

		throw new InvalidOperationException("Failed to create person.");
	}

	/// <inheritdoc />
	public async Task<Person?> GetPersonByIdAsync(Guid id)
	{
		await using var connection = sqlConnectionFactory.CreateConnection();
		await using var command = connection.CreateCommand();

		command.CommandType = CommandType.StoredProcedure;
		command.CommandText = "api.GetPersonById";

		command.Parameters.AddWithValue("@Id", id);

		await connection.OpenAsync();
		await using var reader = await command.ExecuteReaderAsync();

		if (await reader.ReadAsync())
		{
			var firstName = reader.GetString(reader.GetOrdinal("FirstName"));
			var middleNameOrdinal = reader.GetOrdinal("MiddleName");

			var middleName = reader.IsDBNull(middleNameOrdinal) ? null : reader.GetString(middleNameOrdinal);
			var lastName = reader.GetString(reader.GetOrdinal("LastName"));

			return new Person(id, firstName, middleName, lastName);
		}

		return null;
	}
}