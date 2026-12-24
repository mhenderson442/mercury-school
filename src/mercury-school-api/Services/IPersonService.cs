using MercurySchoolApi.Models.Entities;

namespace MercurySchoolApi.Services;

/// <summary>
/// Provides person operations.
/// </summary>
public interface IPersonService
{
	/// <summary>
	/// Creates a person.
	/// </summary>
	/// <param name="firstName">The person's first name.</param>
	/// <param name="middleName">The person's middle name.</param>
	/// <param name="lastName">The person's last name.</param>
	/// <param name="cancellationToken">A token that cancels the operation.</param>
	/// <returns>The created person.</returns>
	Task<Person> CreatePersonAsync(string firstName, string? middleName, string lastName, CancellationToken cancellationToken);
}
