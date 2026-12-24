using MercurySchoolApi.Models.Entities;

namespace MercurySchoolApi.Contracts.Accounts;

/// <summary>
/// Updates the status of an account.
/// </summary>
/// <param name="AccountStatus">The new account status.</param>
public sealed record UpdateAccountStatusRequest(AccountStatus AccountStatus);
