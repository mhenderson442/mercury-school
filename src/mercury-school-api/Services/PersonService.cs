using MercurySchoolApi.Models.Entities;
using MercurySchoolApi.Repositories;

namespace MercurySchoolApi.Services;

/// <summary>
/// Provides person operations.
/// </summary>
/// <param name="personRepository">The repository used to access person data.</param>
public sealed class PersonService(IPersonRepository personRepository) : IPersonService
{
	private readonly IPersonRepository _personRepository = personRepository;

	/// <inheritdoc />
	public Task<Person> CreatePersonAsync(string firstName, string? middleName, string lastName, CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();

		return _personRepository.CreatePersonAsync(firstName, middleName, lastName);
	}
}
