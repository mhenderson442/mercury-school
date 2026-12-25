using MercurySchoolApi.Models.Entities;
using MercurySchoolApi.Contracts.Pagination;

namespace MercurySchoolApi.Services;

/// <summary>
/// Provides person operations.
/// </summary>
public interface IPersonService
{
	/// <summary>
	/// Retrieves a page of people ordered by last name and then first name.
	/// </summary>
	/// <param name="pageNumber">The one-based page number.</param>
	/// <param name="pageSize">The number of people requested per page.</param>
	/// <param name="cancellationToken">A token that cancels the operation.</param>
	/// <returns>The people and paging metadata for the requested page.</returns>
	Task<PagedResponse<Person>> GetPeopleAsync(int pageNumber, int pageSize, CancellationToken cancellationToken);

	/// <summary>
	/// Creates a person.
	/// </summary>
	/// <param name="firstName">The person's first name.</param>
	/// <param name="middleName">The person's middle name.</param>
	/// <param name="lastName">The person's last name.</param>
	/// <param name="cancellationToken">A token that cancels the operation.</param>
	/// <returns>The created person.</returns>
	Task<Person> CreatePersonAsync(string firstName, string? middleName, string lastName, CancellationToken cancellationToken);

	/// <summary>
	/// Retrieves a person by its unique identifier.
	/// </summary>
	/// <param name="personId">The unique identifier of the person.</param>
	/// <param name="cancellationToken">A token that cancels the operation.</param>
	/// <returns>The person matching the specified identifier.</returns>
	Task<Person?> GetPersonByIdAsync(Guid personId, CancellationToken cancellationToken);
}
