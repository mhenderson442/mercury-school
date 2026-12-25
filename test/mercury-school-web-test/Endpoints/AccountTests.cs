using FluentAssertions;
using MercurySchoolApi.Models.Entities;
using MercurySchoolApi.Services;
using MercurySchoolWebTest.TestHelpers;
using MercurySchoolWebTest.TestHelpers.MockedEntities;
using MercurySchoolWebTest.TestHelpers.MockedServices;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Moq;
using System.Net;
using System.Text.Json;

namespace MercurySchoolWebTest.Endpoints;

/// <summary>
/// Provides integration tests for account API endpoints.
/// </summary>
/// <param name="factory">The factory used to create the test web application.</param>
public class AccountTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
	private static readonly JsonSerializerOptions JsonOptions = TestConfiguration.CreateJsonSerializerOptions();
	private readonly WebApplicationFactory<Program> _factory = factory;
	[Fact(DisplayName = "Account endpoint should return 400 Bad Request when ID is missing")]
	public async Task GetAccountEndpoint_ShouldReturn400BadRequestWhenIdIsMissing()
	{
		// Arrange
		var accountService = MockAccountService.CreateMockAccountServiceForGetRequests(MockedAccount.TestAccount, MockedAccount.TestAccountId);

		using var app = CreateWebApplicationFactory(accountService);
		using var client = app.CreateClient();

		// Act
		var response = await client.GetAsync("/api/account");

		// Assert
		response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
	}

	[Fact(DisplayName = "Account endpoint should return the account with the requested ID")]
	public async Task GetAccountEndpoint_ShouldReturnAccountWithRequestedId()
	{
		// Arrange
		var accountService = MockAccountService.CreateMockAccountServiceForGetRequests(MockedAccount.TestAccount, MockedAccount.TestAccountId);

		using var app = CreateWebApplicationFactory(accountService);
		using var client = app.CreateClient();

		// Act
		var response = await client.GetAsync($"/api/account/{MockedAccount.TestAccountId}");
		var account = await response.Content.ReadFromJsonAsync<Account>(JsonOptions);

		// Assert
		response.StatusCode.Should().Be(HttpStatusCode.OK);
		account.Should().NotBeNull();

		account!.Id.Should().Be(MockedAccount.TestAccountId);
		account.Name.Should().Be(MockedAccount.TestAccount.Name);

		accountService.Verify(
			service => service.GetAccountByIdAsync(MockedAccount.TestAccountId, It.IsAny<CancellationToken>()),
			Times.Once);
	}

	[Fact(DisplayName = "PATCH account endpoint should return 204 when status is updated")]
	public async Task PatchAccountEndpoint_ShouldReturn204NoContent_WhenStatusIsUpdated()
	{
		var accountId = MockedAccount.TestAccountId;
		var accountStatus = AccountStatus.Active;

		var accountService = MockAccountService.CreateMockAccountServiceForPatchRequests(accountId, accountStatus);

		var httpContent = CreateJsonContent(accountStatus);
		var requestUri = $"/api/account/{accountId}";

		using var app = CreateWebApplicationFactory(accountService);
		using var client = app.CreateClient();

		var request = new HttpRequestMessage(HttpMethod.Patch, requestUri)
		{
			Content = httpContent
		};

		var response = await client.SendAsync(request);

		response.StatusCode.Should().Be(HttpStatusCode.NoContent);

		accountService.Verify(
			service => service.UpdateAccountStatusAsync(accountId, accountStatus, It.IsAny<CancellationToken>()),
			Times.Once);
	}

	[Theory]
	[InlineData("99")]
	[InlineData("\"NotAStatus\"")]
	public async Task PatchAccountEndpoint_ShouldReturn400BadRequest_WhenStatusIsInvalid(string statusJson)
	{
		var accountId = MockedAccount.TestAccountId;
		var accountService = new Mock<IAccountService>();
		using var app = CreateWebApplicationFactory(accountService);
		using var client = app.CreateClient();
		using var content = new StringContent(statusJson, System.Text.Encoding.UTF8, "application/json");

		var response = await client.PatchAsync(
			$"/api/account/{accountId}",
			content);

		response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
		accountService.Verify(
			service => service.UpdateAccountStatusAsync(
				It.IsAny<Guid>(),
				It.IsAny<AccountStatus>(),
				It.IsAny<CancellationToken>()),
			Times.Never);
	}

	[Fact(DisplayName = "Account endpoint should return 201 Created")]
	public async Task PostAccountEndpoint_ShouldReturn201Created()
	{
		// Arrange
		var account = MockedAccount.TestAccount;
		var accountService = MockAccountService.CreateMockAccountServiceForPostRequests(account);
		using var app = CreateWebApplicationFactory(accountService);

		using var client = app.CreateClient();
		var accountName = "Test account";

		// Act
		var response = await client.PostAsJsonAsync("/api/account", new { Name = accountName });

		// Assert
		response.StatusCode.Should().Be(HttpStatusCode.Created);
		response.Headers.Location.Should().NotBeNull();

		var createdAccount = await response.Content.ReadFromJsonAsync<Account>(JsonOptions);

		createdAccount.Should().NotBeNull();
		createdAccount!.Id.Should().NotBeEmpty();
		createdAccount.Name.Should().Be(accountName);

		response.Headers.Location!.ToString().Should().Be($"/api/account/{createdAccount.Id}");
	}

	[Fact(DisplayName = "Account endpoint should return 400 Bad Request for an invalid account")]
	public async Task PostAccountEndpoint_ShouldReturn400BadRequestForInvalidAccount()
	{
		var accountService = MockAccountService.CreateMockAccountServiceForPostRequests(MockedAccount.TestAccount);

		using var app = CreateWebApplicationFactory(accountService);
		using var client = app.CreateClient();
		var response = await client.PostAsJsonAsync("/api/account", new { Name = "  " });

		response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
	}

	[Fact(DisplayName = "Account endpoint should return 400 Bad Request for invalid input")]
	public async Task PostAccountEndpoint_ShouldReturn400BadRequestForInvalidInput()
	{
		var accountService = MockAccountService.CreateMockAccountServiceForPostRequests(MockedAccount.TestAccount);
		using var app = CreateWebApplicationFactory(accountService);
		using var client = app.CreateClient();
		var response = await client.PostAsync("/api/account", content: null);

		response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
	}

	[Fact(DisplayName = "Account endpoint should return 400 Bad Request when account name is too long")]
	public async Task PostAccountEndpoint_ShouldReturn400BadRequestWhenNameExceedsMaximumLength()
	{
		var accountService = MockAccountService.CreateMockAccountServiceForPostRequests(MockedAccount.TestAccount);
		using var app = CreateWebApplicationFactory(accountService);
		using var client = app.CreateClient();
		var name = new string('A', Account.MaxNameLength + 1);

		var response = await client.PostAsJsonAsync("/api/account", new { Name = name });

		response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
	}

	/// <summary>
	/// Creates JSON HTTP content containing the account status name.
	/// </summary>
	/// <param name="accountStatus">The account status.</param>
	/// <returns>JSON HTTP content for updating the account status.</returns>
	private static JsonContent CreateJsonContent(AccountStatus accountStatus)
	{
		var updateRequest = new { AccountStatus = accountStatus.ToString() };
		var httpContent = JsonContent.Create(updateRequest);

		return httpContent;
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
			   services
				   .RemoveAll<IAccountService>()
				   .AddScoped(_ => accountService.Object);
		   }));
	}
}