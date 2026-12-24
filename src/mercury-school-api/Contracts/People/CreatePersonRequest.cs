namespace MercurySchoolApi.Contracts.People;

/// <summary>
/// Contains the names required to create a person.
/// </summary>
/// <param name="FirstName">The person's first name.</param>
/// <param name="MiddleName">The person's middle name.</param>
/// <param name="LastName">The person's last name.</param>
public sealed record CreatePersonRequest(string FirstName, string? MiddleName, string LastName);
