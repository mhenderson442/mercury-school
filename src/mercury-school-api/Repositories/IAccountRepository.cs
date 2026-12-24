using MercurySchoolApi.Models.Entities;

namespace MercurySchoolApi.Repositories;

/// <summary>
/// Provides operations for retrieving account data.
/// </summary>
/// <remarks>Implementations use the account's unique identifier to access repository data.</remarks>
public interface IAccountRepository
{
	/// <summary>
	/// Retrieves an account by its unique identifier.
	/// </summary>
	/// <param name="id">The unique identifier of the account.</param>
	/// <returns>The account matching the specified identifier.</returns>
	Task<Account> GetAccountByIdAsync(Guid id);

	/// <summary>
	/// Creates a new account with the specified name.
	/// </summary>
	/// <param name="accountName">The name of the account to create.</param>
	/// <returns>A task that represents the asynchronous operation. The task result contains the newly created account.</returns>
	Task<Account> CreateAccountAsync(string accountName);

	/// <summary>
	/// Updates the status of an account.
	/// </summary>
	/// <param name="id">The unique identifier of the account.</param>
	/// <param name="accountStatus">The new account status.</param>
	/// <returns>A task that represents the asynchronous operation.</returns>
	Task UpdateAccountStatusAsync(Guid id, AccountStatus accountStatus);
}
