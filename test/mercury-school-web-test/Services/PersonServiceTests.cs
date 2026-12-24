using FluentAssertions;
using MercurySchoolApi.Models.Entities;
using MercurySchoolApi.Repositories;
using MercurySchoolApi.Services;
using Moq;

namespace MercurySchoolWebTest.Services;

public class PersonServiceTests
{
	[Fact(DisplayName = "CreatePersonAsync should create a new person and return the created person with a valid ID")]
	public async Task CreatePersonAsync_ShouldCreateNewPersonAndReturnCreatedPersonWithValidId()
	{
		// Arrange
		const string firstName = "John";
		const string? middleName = null;
		const string lastName = "UnitTest";

		var expectedPerson = new Person(Guid.NewGuid(), firstName, middleName, lastName);

		var personRepository = new Mock<IPersonRepository>();
		personRepository
			.Setup(repository => repository.CreatePersonAsync(firstName, middleName, lastName))
			.ReturnsAsync(expectedPerson);

		var personService = new PersonService(personRepository.Object);

		// Act
		var person = await personService.CreatePersonAsync(firstName, middleName, lastName, CancellationToken.None);

		// Assert
		person.Should().NotBeNull();
		person.Id.Should().NotBe(Guid.Empty);

		person.Id.Should().Be(expectedPerson.Id);
		person.FirstName.Should().Be(expectedPerson.FirstName);
		person.MiddleName.Should().Be(expectedPerson.MiddleName);
		person.LastName.Should().Be(expectedPerson.LastName);

		personRepository.Verify(
			repository => repository.CreatePersonAsync(firstName, null, lastName),
			Times.Once);
	}
}
