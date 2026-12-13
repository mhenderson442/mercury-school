using MercurySchoolApi.Models.Entities;

namespace MercurySchoolApi.Services;

public interface IAccountService
{
    /// <summary>
    /// Gets the account that matches the specified identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the account.</param>
    /// <param name="cancellationToken">A token that cancels the account lookup.</param>
    /// <returns>The account that matches the specified identifier.</returns>
    Task<Account> GetAccountByIdAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>
    /// Creates a new account.
    /// </summary>
    /// <param name="accountName">The name of the account to create.</param>
    /// <param name="cancellationToken">A token to cancel the account creation operation.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the created account.</returns>
	Task<Account> CreateAccountAsync(string accountName, CancellationToken cancellationToken);
}
