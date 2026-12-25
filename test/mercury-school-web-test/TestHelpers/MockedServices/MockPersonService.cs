using MercurySchoolApi.Models.Entities;
using MercurySchoolApi.Services;
using MercurySchoolWebTest.TestHelpers.MockedContracts;
using Moq;

namespace MercurySchoolWebTest.TestHelpers.MockedServices;

internal static class MockPersonService
{
	/// <summary>
	/// Creates a mock person service configured to return a person for create-person requests.
	/// </summary>
	/// <param name="person">The person returned when CreatePersonAsync is called.</param>
	/// <returns>A mock IPersonService configured for post requests.</returns>
	internal static Mock<IPersonService> CreateMockPersonServiceForPostRequests(Person person)
	{
		var mockPersonService = new Mock<IPersonService>();

		mockPersonService
			.Setup(service => service.CreatePersonAsync(person.FirstName, person.MiddleName, person.LastName, It.IsAny<CancellationToken>()))
			.ReturnsAsync(person);

		return mockPersonService;
	}

	/// <summary>
	/// Creates a mock person service for POST request testing.
	/// </summary>
	/// <returns>A mock instance of the person service.</returns>
	internal static Mock<IPersonService> CreateMockPersonServiceForPostRequests() => new();

	/// <summary>
	/// Creates a mock person service configured to return a person for GET requests.
	/// </summary>
	/// <returns>A mock <see cref="IPersonService"/> configured to retrieve a person by identifier.</returns>
	internal static Mock<IPersonService> CreateMockPersonServiceForGetRequests()
	{
		var mockPersonService = new Mock<IPersonService>();

		mockPersonService
			.Setup(service => service.GetPersonByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
			.ReturnsAsync((Guid personId, CancellationToken cancellationToken) =>
			{
				return new Person(personId, "John", null, "Doe");
			});

		return mockPersonService;
	}

	/// <summary>
	/// Creates a mock person service configured for get-people requests.
	/// </summary>
	/// <returns>A mock person service that returns the mocked person page response for the default request.</returns>
	internal static Mock<IPersonService> CreateMockPersonServiceForGetPeopleRequests(List<Person> people, int pageNumber = 1, int pageSize = 25)
	{
		var pageResponse = MockedPersonPageResponse.CreateMockedPersonPageResponse(pageNumber, pageSize, people.Count);

		var mockPersonService = new Mock<IPersonService>();

		mockPersonService
			.Setup(service => service.GetPeopleAsync(pageNumber, pageSize, It.IsAny<CancellationToken>()))
			.ReturnsAsync(pageResponse);

		return mockPersonService;
	}
}