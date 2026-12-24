using FluentAssertions;
using MercurySchoolApi.Contracts.People;
using MercurySchoolApi.Models.Entities;
using MercurySchoolApi.Services;
using MercurySchoolWebTest.TestHelpers.MockedEntities;
using MercurySchoolWebTest.TestHelpers.MockedServices;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Moq;
using System.Net;
using System.Text;

namespace MercurySchoolWebTest.Endpoints;

public class PersonEndpointTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
	private readonly WebApplicationFactory<Program> _factory = factory;

	[Fact]
	public async Task PostPersonEndpoint_WhenRequestIsValid_ReturnsCreatedPerson()
	{
		// Arrange
		var expectedPerson = MockedPerson.TestPerson;
		var createPersonRequest = new CreatePersonRequest(expectedPerson.FirstName, expectedPerson.MiddleName, expectedPerson.LastName);

		var personService = MockPersonService.CreateMockPersonServiceForPostRequests(expectedPerson);

		using var app = CreateWebApplicationFactory(personService);
		using var client = app.CreateClient();

		// Act
		var response = await client.PostAsJsonAsync("/api/person", createPersonRequest);
		var person = await response.Content.ReadFromJsonAsync<Person>();

		// Assert
		response.StatusCode.Should().Be(HttpStatusCode.Created);
		response.Headers.Location!.ToString().Should().Be($"/api/person/{expectedPerson.Id}");

		person.Should().NotBeNull();
		person!.Id.Should().Be(expectedPerson.Id);
		
		person.FirstName.Should().Be(expectedPerson.FirstName);
		person.LastName.Should().Be(expectedPerson.LastName);
		
		person.Name.Should().Be(expectedPerson.Name);
		personService.Verify(
			service => service.CreatePersonAsync(MockedPerson.TestPerson.FirstName, MockedPerson.TestPerson.MiddleName, MockedPerson.TestPerson.LastName, It.IsAny<CancellationToken>()),
			Times.Once);
	}

	[Theory]
	[InlineData("", null, "UnitTest")]
	[InlineData("John", " ", "UnitTest")]
	[InlineData("John", "Q", "UnitTest")]
	public async Task PostPersonEndpoint_WhenNameIsInvalid_ReturnsBadRequest(string firstName, string? middleName, string lastName)
	{
		// Arrange
		var createPersonRequest = new CreatePersonRequest(firstName, middleName, lastName);
		var personService = MockPersonService.CreateMockPersonServiceForPostRequests();

		using var app = CreateWebApplicationFactory(personService);
		using var client = app.CreateClient();

		// Act
		var response = await client.PostAsJsonAsync("/api/person", createPersonRequest);

		// Assert
		response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

		personService.Verify(
			service => service.CreatePersonAsync(
				It.IsAny<string>(),
				It.IsAny<string>(),
				It.IsAny<string>(),
				It.IsAny<CancellationToken>()),
			Times.Never);
	}

	[Theory]
	[InlineData("{\"firstName\":null,\"middleName\":null,\"lastName\":\"UnitTest\"}")]
	[InlineData("{\"firstName\":\"John\",\"middleName\":null,\"lastName\":null}")]
	public async Task PostPersonEndpoint_WhenNameIsNull_ReturnsBadRequest(string requestJson)
	{
		// Arrange
		var personService = MockPersonService.CreateMockPersonServiceForPostRequests();
		using var app = CreateWebApplicationFactory(personService);

		using var client = app.CreateClient();
		using var content = new StringContent(requestJson, Encoding.UTF8, "application/json");

		// Act
		var response = await client.PostAsync("/api/person", content);

		// Assert
		response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
		personService.Verify(
			service => service.CreatePersonAsync(
			It.IsAny<string>(),
			It.IsAny<string>(),
			It.IsAny<string>(),
			It.IsAny<CancellationToken>()),
			Times.Never);
	}

	/// <summary>
	/// Creates a web application factory configured with the specified person service mock.
	/// </summary>
	/// <remarks>The existing person service registration is replaced with a scoped registration backed by the
	/// mock.</remarks>
	/// <param name="personService">The mock implementation of the person service to register for test requests.</param>
	/// <returns>A web application factory configured to use the specified person service mock.</returns>
	private WebApplicationFactory<Program> CreateWebApplicationFactory(Mock<IPersonService> personService)
	{
		return _factory.WithWebHostBuilder(builder =>
			builder.ConfigureTestServices(services =>
			{
				services.RemoveAll<IPersonService>();
				services.AddScoped(_ => personService.Object);
			}));
	}
}
