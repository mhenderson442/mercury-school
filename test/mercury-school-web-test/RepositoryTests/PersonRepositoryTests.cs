using FluentAssertions;
using MercurySchoolApi.Infrastructure.SqlServer;
using MercurySchoolApi.Repositories;
using MercurySchoolWebTest.TestHelpers;
using MercurySchoolWebTest.TestHelpers.MockedEntities;

namespace MercurySchoolWebTest.RepositoryTests;

public class PersonRepositoryTests
{
	[Theory(DisplayName = "CreatePersonAsync should create a new person and return the created person with a valid ID")]
	[InlineData("John", null, "Public")]
	[InlineData("John", "Quinn", "Public")]
	public async Task CreatePersonAsync_ShouldCreateNewPersonAndReturnCreatedPersonWithValidId(string firstName, string? middleName, string lastName)
	{
		// Arrange
		var configuration = TestConfiguration.CreateSqlServerConfiguration();
		var connectionFactory = new SqlConnectionFactory(configuration);

		var personRepository = new PersonRepository(connectionFactory);

		// Act
		var createdPerson = await personRepository.CreatePersonAsync(firstName, middleName, lastName);

		// Assert
		createdPerson.Should().NotBeNull();
		createdPerson.Id.Should().NotBe(Guid.Empty);
		createdPerson.FirstName.Should().Be(firstName);
		createdPerson.MiddleName.Should().Be(middleName);
		createdPerson.LastName.Should().Be(lastName);
	}

	[Theory(DisplayName = "GetPersonByIdAsync should return the person with the requested ID")]
	[InlineData(true)]
	[InlineData(false)]
	public async Task GetPersonByIdAsync_ShouldReturnPersonWithRequestedId(bool withMiddleName)
	{
		// Arrange
		var id = withMiddleName ? MockedPerson.ValidNamePersonId : MockedPerson.ValidNoMidddleNamePersonId;

		var configuration = TestConfiguration.CreateSqlServerConfiguration();
		var connectionFactory = new SqlConnectionFactory(configuration);

		var personRepository = new PersonRepository(connectionFactory);

		// Act
		var person = await personRepository.GetPersonByIdAsync(id);

		// Assert
		person.Should().NotBeNull();
		person.MiddleName.Should().Be(withMiddleName ? "Quinn" : null);
		person.Id.Should().Be(id);
	}	
}