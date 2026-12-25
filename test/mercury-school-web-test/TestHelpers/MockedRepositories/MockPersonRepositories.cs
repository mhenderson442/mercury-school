using MercurySchoolApi.Contracts.Pagination;
using MercurySchoolApi.Models.Entities;
using MercurySchoolApi.Repositories;
using Moq;

namespace MercurySchoolWebTest.TestHelpers.MockedRepositories;

internal class MockPersonRepositories
{
	/// <summary>
	/// Creates a mock person repository configured for get-people requests.
	/// </summary>
	/// <param name="expectedPage">The paged response returned for requests for the second page of 25 people.</param>
	/// <returns>A mock person repository configured to return <paramref name="expectedPage" />.</returns>
	internal static Mock<IPersonRepository> CreateMockPersonRepositoryForGetPeopleRequests(PagedResponse<Person> expectedPage)
	{
		var personRepository = new Mock<IPersonRepository>();

		personRepository
			.Setup(repository => repository.GetPeopleAsync(expectedPage.PageNumber, expectedPage.PageSize))
			.ReturnsAsync(expectedPage);

		return personRepository;
	}

	/// <summary>
	/// Creates a mock person repository configured for create-person requests.
	/// </summary>
	/// <param name="expectedPerson">The person expected by the repository for create-person requests.</param>
	/// <returns>A mock person repository configured to return the expected person.</returns>
	internal static Mock<IPersonRepository> CreateMockPersonRepositoryForCreatePersonRequests(Person expectedPerson)
	{
		var personRepository = new Mock<IPersonRepository>();

		personRepository
			.Setup(repository => repository.CreatePersonAsync(expectedPerson.FirstName, expectedPerson.MiddleName, expectedPerson.LastName))
			.ReturnsAsync(expectedPerson);
		
		return personRepository;
	}

	/// <summary>
	/// Creates a mock person repository configured to return the specified person for get-person-by-ID requests.
	/// </summary>
	/// <param name="expectedPerson">The person expected from requests matching its ID.</param>
	/// <returns>A mock person repository configured to return <paramref name="expectedPerson" />.</returns>
	internal static Mock<IPersonRepository> CreateMockPersonRepositoryForGetPersonByIdRequests(Person expectedPerson)
	{
		var personRepository = new Mock<IPersonRepository>();

		personRepository
			.Setup(repository => repository.GetPersonByIdAsync(expectedPerson.Id))
			.ReturnsAsync(expectedPerson);
		return personRepository;
	}
}