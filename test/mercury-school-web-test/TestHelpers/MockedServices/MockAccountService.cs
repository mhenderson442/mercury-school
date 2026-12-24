using MercurySchoolApi.Models.Entities;
using MercurySchoolApi.Services;
using Moq;

namespace MercurySchoolWebTest.TestHelpers.MockedServices;

internal static class MockAccountService
{
	/// <summary>
	/// Creates a mock account service configured to return the expected account for the specified identifier.
	/// </summary>
	/// <param name="expectedAccount">The account returned when the mock service retrieves an account.</param>
	/// <param name="id">The identifier used to match account retrieval requests.</param>
	/// <returns>A mock account service configured for the specified account and identifier.</returns>
	public static Mock<IAccountService> CreateMockAccountServiceForGetRequests(Account expectedAccount, Guid id)
	{
		var accountService = new Mock<IAccountService>();
		accountService
			.Setup(service => service.GetAccountByIdAsync(id, It.IsAny<CancellationToken>()))
			.ReturnsAsync(expectedAccount);

		return accountService;
	}

	/// <summary>
	/// Creates a mock account service configured for account creation POST requests.
	/// </summary>
	/// <param name="expectedAccount">The account returned by the mock when an account is created.</param>
	/// <returns>A mock account service configured to return the expected account.</returns>
	public static Mock<IAccountService> CreateMockAccountServiceForPostRequests(Account expectedAccount)
	{
		var accountService = new Mock<IAccountService>();
		accountService
			.Setup(service => service.CreateAccountAsync(expectedAccount.Name, It.IsAny<CancellationToken>()))
			.ReturnsAsync(expectedAccount);

		return accountService;
	}

	/// <summary>
	/// Creates a mock account service configured to complete account status update requests.
	/// </summary>
	/// <param name="id">The account identifier.</param>
	/// <param name="accountStatus">The account status to apply.</param>
	/// <returns>A mock account service configured for account status patch requests.</returns>
	public static Mock<IAccountService> CreateMockAccountServiceForPatchRequests(Guid id, AccountStatus accountStatus)
	{
		var accountService = new Mock<IAccountService>();
		accountService
			.Setup(service => service.UpdateAccountStatusAsync(id, accountStatus, It.IsAny<CancellationToken>()))
			.Returns(Task.CompletedTask);

		return accountService;
	}
}