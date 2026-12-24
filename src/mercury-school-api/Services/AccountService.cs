using MercurySchoolApi.Models.Entities;
using MercurySchoolApi.Repositories;

namespace MercurySchoolApi.Services;

/// <summary>
/// Provides account operations.
/// </summary>
/// <param name="accountRepository">The repository used to access account data.</param>
public sealed class AccountService(IAccountRepository accountRepository) : IAccountService
{

	/// <summary>
	/// The repository used to access account data.
	/// </summary>
	private readonly IAccountRepository _accountRepository = accountRepository;

	/// <inheritdoc />
	public async Task<Account> CreateAccountAsync(string accountName, CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();

		var account = await _accountRepository.CreateAccountAsync(accountName);

		return account;
	}

	/// <inheritdoc />
	public async Task<Account> GetAccountByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var account = await _accountRepository.GetAccountByIdAsync(id);

		return account;
    }

	/// <inheritdoc />
	public async Task UpdateAccountStatusAsync(Guid id, AccountStatus accountStatus, CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();

		await _accountRepository.UpdateAccountStatusAsync(id, accountStatus);
	}
}
