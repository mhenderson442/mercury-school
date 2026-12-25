using MercurySchoolApi.Models.Entities;
using MercurySchoolApi.Repositories;
using MercurySchoolApi.Contracts.Pagination;

namespace MercurySchoolApi.Services;

/// <summary>
/// Provides person operations.
/// </summary>
/// <param name="personRepository">The repository used to access person data.</param>
public sealed class PersonService(IPersonRepository personRepository) : IPersonService
{
	private readonly IPersonRepository _personRepository = personRepository;

	/// <inheritdoc />
	public async Task<PagedResponse<Person>> GetPeopleAsync(int pageNumber, int pageSize, CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();

		return await _personRepository.GetPeopleAsync(pageNumber, pageSize);
	}

	/// <inheritdoc />
	public async Task<Person> CreatePersonAsync(string firstName, string? middleName, string lastName, CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();

		return await _personRepository.CreatePersonAsync(firstName, middleName, lastName);
	}

	/// <inheritdoc />
	public async Task<Person?> GetPersonByIdAsync(Guid personId, CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();

		return await _personRepository.GetPersonByIdAsync(personId);
	}
}
