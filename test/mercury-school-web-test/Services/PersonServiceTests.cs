using FluentAssertions;
using MercurySchoolApi.Services;
using MercurySchoolWebTest.TestHelpers.MockedContracts;
using MercurySchoolWebTest.TestHelpers.MockedEntities;
using MercurySchoolWebTest.TestHelpers.MockedRepositories;
using Moq;

namespace MercurySchoolWebTest.Services;

public class PersonServiceTests
{
	[Fact(DisplayName = "GetPeopleAsync should return the expected page from the repository")]
	public async Task GetPeopleAsync_ShouldReturnPageFromRepository()
	{
		// Arrange
		int pageNumber = 2;
		int pageSize = 25;

		var people = MockedPersonPageResponse.CreateMockedPeopleList(60);
		var expectedPage = MockedPersonPageResponse.CreateMockedPersonPageResponse(pageNumber, pageSize, people.Count);

		var personRepository = MockPersonRepositories.CreateMockPersonRepositoryForGetPeopleRequests(expectedPage);
		var personService = new PersonService(personRepository.Object);

		// Act
		var page = await personService.GetPeopleAsync(pageNumber, pageSize, CancellationToken.None);

		// Assert
		page.Should().BeSameAs(expectedPage);
		personRepository.Verify(repository => repository.GetPeopleAsync(pageNumber, pageSize), Times.Once);
	}

	[Fact(DisplayName = "CreatePersonAsync should create a new person and return the created person with a valid ID")]
	public async Task CreatePersonAsync_ShouldCreateNewPersonAndReturnCreatedPersonWithValidId()
	{
		// Arrange
		var expectedPerson = MockedPerson.TestPerson;

		var personRepository = MockPersonRepositories.CreateMockPersonRepositoryForCreatePersonRequests(expectedPerson);
		var personService = new PersonService(personRepository.Object);

		// Act
		var person = await personService.CreatePersonAsync(expectedPerson.FirstName, expectedPerson.MiddleName, expectedPerson.LastName, CancellationToken.None);

		// Assert
		person.Should().NotBeNull();
		person.Id.Should().NotBe(Guid.Empty);

		person.Id.Should().Be(expectedPerson.Id);
		person.FirstName.Should().Be(expectedPerson.FirstName);

		person.MiddleName.Should().Be(expectedPerson.MiddleName);
		person.LastName.Should().Be(expectedPerson.LastName);

		personRepository.Verify(
			repository => repository.CreatePersonAsync(expectedPerson.FirstName, expectedPerson.MiddleName, expectedPerson.LastName),
			Times.Once);
	}

	[Fact(DisplayName = "GetPersonByIdAsync should return the person with the specified ID")]
	public async Task GetPersonByIdAsync_ShouldReturnPersonWithSpecifiedId()
	{
		// Arrange
		var expectedPerson = MockedPerson.TestPerson;
		var personRepository = MockPersonRepositories.CreateMockPersonRepositoryForGetPersonByIdRequests(expectedPerson);

		var personService = new PersonService(personRepository.Object);

		// Act
		var person = await personService.GetPersonByIdAsync(expectedPerson.Id, CancellationToken.None);

		// Assert
		person.Should().NotBeNull();
		person.Id.Should().Be(expectedPerson.Id);

		person.FirstName.Should().Be(expectedPerson.FirstName);
		person.MiddleName.Should().Be(expectedPerson.MiddleName);

		person.LastName.Should().Be(expectedPerson.LastName);
		personRepository.Verify(
			repository => repository.GetPersonByIdAsync(expectedPerson.Id),
			Times.Once);
	}
}