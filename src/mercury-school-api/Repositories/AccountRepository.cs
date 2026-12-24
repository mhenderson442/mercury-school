using MercurySchoolApi.Infrastructure.SqlServer;
using MercurySchoolApi.Models.Entities;
using System.Data;

namespace MercurySchoolApi.Repositories;

/// <inheritdoc />
public class AccountRepository(ISqlConnectionFactory sqlConnectionFactory) : IAccountRepository
{
	public async Task<Account> CreateAccountAsync(string accountName)
	{
		ValidateAccountName(accountName);

		await using var connection = sqlConnectionFactory.CreateConnection();
		await using var command = connection.CreateCommand();

		command.CommandType = CommandType.StoredProcedure;
		command.CommandText = "api.CreateAccount";
		command.Parameters.AddWithValue("@Name", accountName);

		await connection.OpenAsync();
		await using var reader = await command.ExecuteReaderAsync();

		if (await reader.ReadAsync())
		{
			var id = reader.GetGuid(reader.GetOrdinal("Id"));
			var name = reader.GetString(reader.GetOrdinal("Name"));

			return new Account(id, name);
		}

		throw new InvalidOperationException("Failed to create account.");
	}

	public async Task<Account> GetAccountByIdAsync(Guid id)
	{
		await using var connection = sqlConnectionFactory.CreateConnection();
		await using var command = connection.CreateCommand();

		command.CommandText = "api.GetAccountById";
		command.CommandType = CommandType.StoredProcedure;
		command.Parameters.AddWithValue("@Id", id);

		await connection.OpenAsync();
		await using var reader = await command.ExecuteReaderAsync();

		if (await reader.ReadAsync())
		{
			var name = reader.GetString(reader.GetOrdinal("Name"));
			var accountStatusId = reader.GetInt32(reader.GetOrdinal("AccountStatusId"));
			return new Account(id, name, (AccountStatus)accountStatusId);
		}

		throw new InvalidOperationException($"No account found with ID {id}");
	}

	public async Task UpdateAccountStatusAsync(Guid id, AccountStatus accountStatus)
	{
		await using var connection = sqlConnectionFactory.CreateConnection();
		await using var command = connection.CreateCommand();

		command.CommandText = "api.UpdateAccountStatus";
		command.CommandType = CommandType.StoredProcedure;
		command.Parameters.AddWithValue("@Id", id);
		command.Parameters.AddWithValue("@AccountStatusId", accountStatus);

		await connection.OpenAsync();
		await command.ExecuteNonQueryAsync();
	}

	/// <summary>
	/// Validates an account name.
	/// </summary>
	/// <param name="accountName">The account name to validate.</param>
	/// <exception cref="ArgumentException">Thrown when <paramref name="accountName"/> is null or consists only of whitespace, or exceeds <see
	/// cref="Account.MaxNameLength"/> characters.</exception>
	private static void ValidateAccountName(string accountName)
	{
		if (string.IsNullOrWhiteSpace(accountName))
		{
			throw new ArgumentException("Account name cannot be null or whitespace.", nameof(accountName));
		}

		if (accountName.Length > Account.MaxNameLength)
		{
			throw new ArgumentException($"Account name cannot exceed {Account.MaxNameLength} characters.", nameof(accountName));
		}
	}
}