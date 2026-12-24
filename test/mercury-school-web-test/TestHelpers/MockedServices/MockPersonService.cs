using MercurySchoolApi.Models.Entities;
using MercurySchoolApi.Services;
using Moq;

namespace MercurySchoolWebTest.TestHelpers.MockedServices;

internal static class MockPersonService
{
	/// <summary>
	/// Creates a mock person service configured to return a person for create-person requests.
	/// </summary>
	/// <param name="person">The person returned when CreatePersonAsync is called.</param>
	/// <returns>A mock IPersonService configured for post requests.</returns>
	public static Mock<IPersonService> CreateMockPersonServiceForPostRequests(Person person)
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
	public static Mock<IPersonService> CreateMockPersonServiceForPostRequests() => new();

}