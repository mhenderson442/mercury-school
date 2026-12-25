using MercurySchoolApi.Models.Entities;
using MercurySchoolApi.Contracts.Pagination;

namespace MercurySchoolApi.Repositories;

/// <summary>
/// Provides persistence operations for people.
/// </summary>
public interface IPersonRepository
{
	/// <summary>
	/// Retrieves a page of people ordered by last name and then first name.
	/// </summary>
	/// <param name="pageNumber">The one-based page number.</param>
	/// <param name="pageSize">The number of people requested per page.</param>
	/// <returns>The people and paging metadata for the requested page.</returns>
	Task<PagedResponse<Person>> GetPeopleAsync(int pageNumber, int pageSize);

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
	Task<Person?> GetPersonByIdAsync(Guid id);
}
