using MercurySchoolApi.Models.Entities;

namespace MercurySchoolApi.Repositories;

/// <summary>
/// Provides persistence operations for people.
/// </summary>
public interface IPersonRepository
{
	/// <summary>
	/// Creates a person.
	/// </summary>
	/// <param name="firstName">The person's first name.</param>
	/// <param name="middleName">The person's middle name.</param>
	/// <param name="lastName">The person's last name.</param>
	/// <returns>The created person.</returns>
	Task<Person> CreatePersonAsync(string firstName, string? middleName, string lastName);
	
	/// <summary>
	/// Gets a person by their identifier.
	/// </summary>
	/// <param name="id">The person's identifier.</param>
	/// <returns>The person with the specified identifier.</returns>
	Task<Person> GetPersonByIdAsync(Guid id);
}
