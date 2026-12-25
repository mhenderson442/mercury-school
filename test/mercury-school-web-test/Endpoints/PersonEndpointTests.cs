using FluentAssertions;
using MercurySchoolApi.Contracts.Pagination;
using MercurySchoolApi.Contracts.People;
using MercurySchoolApi.Models.Entities;
using MercurySchoolApi.Services;
using MercurySchoolWebTest.TestHelpers.MockedContracts;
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

/// <summary>
/// Provides integration tests for the person endpoints.
/// </summary>
/// <param name="factory">The factory used to create the test web application.</param>
public class PersonEndpointTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
	private readonly WebApplicationFactory<Program> _factory = factory;

	[Fact(DisplayName = "GetPeopleEndpoint, when paging is omitted, uses the default page")]
	public async Task GetPeopleEndpoint_WhenPagingIsOmitted_UsesDefaultPage()
	{
		// Arrange
		var people = MockedPersonPageResponse.CreateMockedPeopleList();
		var personService = MockPersonService.CreateMockPersonServiceForGetPeopleRequests(people);

		using var app = CreateWebApplicationFactory(personService);
		using var client = app.CreateClient();

		// Act
		var response = await client.GetAsync("/api/person");
		var page = await response.Content.ReadFromJsonAsync<PagedResponse<Person>>();

		// Assert
		response.StatusCode.Should().Be(HttpStatusCode.OK);
		page.Should().NotBeNull();
		page!.PageNumber.Should().Be(1);
		page.PageSize.Should().Be(25);
		page.TotalCount.Should().Be(people.Count);
		page.Items.Should().ContainSingle(person => person.Id == MockedPerson.TestPerson.Id);

		personService.Verify(
			service => service.GetPeopleAsync(1, 25, It.IsAny<CancellationToken>()),
			Times.Once);
	}

	[Fact(DisplayName = "GetPeopleEndpoint, when requested page size exceeds the maximum, caps the page size")]
	public async Task GetPeopleEndpoint_WhenPageSizeExceedsMaximum_CapsPageSize()
	{
		// Arrange
		var personService = new Mock<IPersonService>();
		personService
			.Setup(service => service.GetPeopleAsync(3, 100, It.IsAny<CancellationToken>()))
			.ReturnsAsync(new PagedResponse<Person>([], 3, 100, 0));

		using var app = CreateWebApplicationFactory(personService);
		using var client = app.CreateClient();

		// Act
		var response = await client.GetAsync("/api/person?pageNumber=3&pageSize=150");

		// Assert
		response.StatusCode.Should().Be(HttpStatusCode.OK);
		personService.Verify(
			service => service.GetPeopleAsync(3, 100, It.IsAny<CancellationToken>()),
			Times.Once);
	}

	[Theory]
	[InlineData("?pageNumber=0")]
	[InlineData("?pageSize=0")]
	[InlineData("?pageSize=-1")]
	public async Task GetPeopleEndpoint_WhenPagingValueIsInvalid_ReturnsBadRequest(string query)
	{
		// Arrange
		var personService = new Mock<IPersonService>();
		using var app = CreateWebApplicationFactory(personService);
		using var client = app.CreateClient();

		// Act
		var response = await client.GetAsync($"/api/person{query}");

		// Assert
		response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
		personService.Verify(
			service => service.GetPeopleAsync(
				It.IsAny<int>(),
				It.IsAny<int>(),
				It.IsAny<CancellationToken>()),
			Times.Never);
	}

	[Fact(DisplayName = "PostPersonEndpoint, when request is valid, returns created person")]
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

	[Theory(DisplayName = "PostPersonEndpoint, when name is invalid, returns bad request")]
	[InlineData("", null, "UnitTest")]
	[InlineData("John", " ", "UnitTest")]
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

	[Theory(DisplayName = "PostPersonEndpoint, when name is null, returns bad request")]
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

	[Fact(DisplayName = "GetPersonEndpoint, when person exists, returns the person")]
	public async Task GetPersonEndpoint_WhenPersonExists_ReturnsPerson()
	{
		// Arrange
		var personId = Guid.NewGuid();
		const string firstName = "John";
		const string? middleName = null;
		const string lastName = "Doe";

		var expectedPerson = new Person(personId, firstName, middleName, lastName);

		var personService = MockPersonService.CreateMockPersonServiceForGetRequests();
		personService
			.Setup(service => service.GetPersonByIdAsync(personId, CancellationToken.None))
			.ReturnsAsync(expectedPerson);

		using var app = CreateWebApplicationFactory(personService);
		using var client = app.CreateClient();

		// Act
		var response = await client.GetAsync($"/api/person/{personId}");

		// Assert
		response.StatusCode.Should().Be(HttpStatusCode.OK);
		
		var person = await response.Content.ReadFromJsonAsync<Person>();
		person.Should().NotBeNull();
		person.Id.Should().Be(expectedPerson.Id);
		person.FirstName.Should().Be(expectedPerson.FirstName);
		person.MiddleName.Should().Be(expectedPerson.MiddleName);
		person.LastName.Should().Be(expectedPerson.LastName);
	}

	[Fact(DisplayName = "GetPersonEndpoint, when person does not exist, returns not found")]
	public async Task GetPersonEndpoint_WhenPersonDoesNotExist_ReturnsNotFound()
	{
		// Arrange
		var personId = Guid.NewGuid();
		var personService = MockPersonService.CreateMockPersonServiceForGetRequests();
		personService
			.Setup(service => service.GetPersonByIdAsync(personId, It.IsAny<CancellationToken>()))
			.ReturnsAsync((Person?)null);

		using var app = CreateWebApplicationFactory(personService);
		using var client = app.CreateClient();

		// Act
		var response = await client.GetAsync($"/api/person/{personId}");

		// Assert
		response.StatusCode.Should().Be(HttpStatusCode.NotFound);
		personService.Verify(
			service => service.GetPersonByIdAsync(personId, It.IsAny<CancellationToken>()),
			Times.Once);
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
