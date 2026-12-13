using FluentAssertions;
using MercurySchoolApi.Models.Entities;
using MercurySchoolApi.Services;
using Microsoft.AspNetCore.TestHost;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Moq;
using System.Net;

namespace MercurySchoolWebTest.Endpoints;

public class AccountTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
	private readonly WebApplicationFactory<Program> _factory = factory;

	[Fact(DisplayName = "Account endpoint should return 400 Bad Request when ID is missing")]
	public async Task GetAccountEndpoint_ShouldReturn400BadRequestWhenIdIsMissing()
	{
		using var client = _factory.CreateClient();

		var response = await client.GetAsync("/api/account");

		response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
	}

	[Fact(DisplayName = "Account endpoint should return the account with the requested ID")]
	public async Task GetAccountEndpoint_ShouldReturnAccountWithRequestedId()
	{
		var id = Guid.NewGuid();
		var expectedAccount = new Account(id, "Test account");
		var accountService = CreateMockAccountService(expectedAccount, id);

		using var app = CreateWebApplicationFactory(accountService);
		using var client = app.CreateClient();

		var response = await client.GetAsync($"/api/account/{id}");
		var account = await response.Content.ReadFromJsonAsync<Account>();

		response.StatusCode.Should().Be(HttpStatusCode.OK);
		account.Should().NotBeNull();
		
		account!.Id.Should().Be(id);
		account.Name.Should().Be(expectedAccount.Name);
		
		accountService.Verify(
			service => service.GetAccountByIdAsync(id, It.IsAny<CancellationToken>()),
			Times.Once);
	}

	[Fact(DisplayName = "Account endpoint should return 201 Created")]
	public async Task PostAccountEndpoint_ShouldReturn201Created()
	{
		using var client = _factory.CreateClient();
		var accountName = "Test account";

		var response = await client.PostAsJsonAsync("/api/account", new { Name = accountName });

		response.StatusCode.Should().Be(HttpStatusCode.Created);
		response.Headers.Location.Should().NotBeNull();

		var createdAccount = await response.Content.ReadFromJsonAsync<Account>();
		
		createdAccount.Should().NotBeNull();
		createdAccount!.Id.Should().NotBeEmpty();
		createdAccount.Name.Should().Be(accountName);
		
		response.Headers.Location!.ToString().Should().Be($"/api/account/{createdAccount.Id}");
	}

	[Fact(DisplayName = "Account endpoint should return 400 Bad Request for an invalid account")]
	public async Task PostAccountEndpoint_ShouldReturn400BadRequestForInvalidAccount()
	{
		using var client = _factory.CreateClient();
		var response = await client.PostAsJsonAsync("/api/account", new { Name = "  " });

		response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
	}

	[Fact(DisplayName = "Account endpoint should return 400 Bad Request when account name is too long")]
	public async Task PostAccountEndpoint_ShouldReturn400BadRequestWhenNameExceedsMaximumLength()
	{
		using var client = _factory.CreateClient();
		var name = new string('A', Account.MaxNameLength + 1);

		var response = await client.PostAsJsonAsync("/api/account", new { Name = name });

		response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
	}

	[Fact(DisplayName = "Account endpoint should return 400 Bad Request for invalid input")]
	public async Task PostAccountEndpoint_ShouldReturn400BadRequestForInvalidInput()
	{
		using var client = _factory.CreateClient();
		var response = await client.PostAsync("/api/account", content: null);

		response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
	}

	/// <summary>
	/// Creates a mock account service configured to return the expected account for the specified identifier.
	/// </summary>
	/// <param name="expectedAccount">The account returned when the mock service retrieves an account.</param>
	/// <param name="id">The identifier used to match account retrieval requests.</param>
	/// <returns>A mock account service configured for the specified account and identifier.</returns>
	private static Mock<IAccountService> CreateMockAccountService(Account expectedAccount, Guid id)
	{

		var accountService = new Mock<IAccountService>();
		accountService
			.Setup(service => service.GetAccountByIdAsync(id, It.IsAny<CancellationToken>()))
			.ReturnsAsync(expectedAccount);

		return accountService;
	}

	/// <summary>
	/// Creates a web application factory configured with a mock account service.
	/// </summary>
	/// <returns>A web application factory configured with an in-memory mock account service.</returns>
	private WebApplicationFactory<Program> CreateWebApplicationFactory(Mock<IAccountService> accountService)
	{
		return _factory.WithWebHostBuilder(builder =>
		   builder.ConfigureTestServices(services =>
		   {
			   services.RemoveAll<IAccountService>();
			   services.AddSingleton(accountService.Object);
		   }));
	}
}