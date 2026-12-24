namespace MercurySchoolApi.Contracts.Accounts;

/// <summary>
/// Represents a request to create an account.
/// </summary>
/// <param name="Name">The account holder's name.</param>
public sealed record CreateAccountRequest(string? Name);
