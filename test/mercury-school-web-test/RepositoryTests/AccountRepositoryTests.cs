using FluentAssertions;
using MercurySchoolApi.Infrastructure.SqlServer;
using MercurySchoolApi.Models.Entities;
using MercurySchoolApi.Repositories;
using MercurySchoolWebTest.TestHelpers;
using MercurySchoolWebTest.TestHelpers.MockedEntities;
using Moq;

namespace MercurySchoolWebTest.RepositoryTests;

public class AccountRepositoryTests
{
	[Fact(DisplayName = "CreateAccountAsync should create a new account and return the created account with a valid ID")]
	public async Task CreateAccountAsync_ShouldCreateNewAccountAndReturnCreatedAccountWithValidId()
	{
		// Arrange
		var configuration = TestConfiguration.CreateSqlServerConfiguration();
		var connectionFactory = new SqlConnectionFactory(configuration);

		var accountRepository = new AccountRepository(connectionFactory);
		var accountName = $"Test Account {Guid.NewGuid():N}";

		// Act
		var createdAccount = await accountRepository.CreateAccountAsync(accountName);

		// Assert
		createdAccount.Should().NotBeNull();
		createdAccount.Id.Should().NotBe(Guid.Empty);
		createdAccount.Name.Should().Be(accountName);
	}

	[Fact(DisplayName = "CreateAccountAsync should throw ArgumentException when account creation fails")]
	public async Task CreateAccountAsync_ShouldThrowArgumentExceptionWhenAccountCreationFails()
	{
		// Arrange
		var configuration = TestConfiguration.CreateSqlServerConfiguration();
		var connectionFactory = new SqlConnectionFactory(configuration);
		var accountRepository = new AccountRepository(connectionFactory);
		var accountName = string.Empty;

		// Act
		Func<Task> act = () => accountRepository.CreateAccountAsync(accountName);

		// Assert
		await act.Should().ThrowAsync<ArgumentException>();
	}

	[Fact(DisplayName = "CreateAccountAsync should reject names longer than the maximum length")]
	public async Task CreateAccountAsync_ShouldThrowArgumentExceptionWhenNameExceedsMaximumLength()
	{
		var connectionFactory = new Mock<ISqlConnectionFactory>();
		var accountRepository = new AccountRepository(connectionFactory.Object);
		var accountName = new string('A', Account.MaxNameLength + 1);

		Func<Task> act = () => accountRepository.CreateAccountAsync(accountName);

		await act.Should().ThrowAsync<ArgumentException>()
			.WithParameterName("accountName");
		connectionFactory.Verify(factory => factory.CreateConnection(), Times.Never);
	}

	[Fact(DisplayName = "GetAccountByIdAsync should return an account when a valid ID is provided")]
	public async Task GetAccountByIdAsync_ShouldReturnAccountWhenValidIdProvided()
	{
		// Arrange
		var configuration = TestConfiguration.CreateSqlServerConfiguration();
		var connectionFactory = new SqlConnectionFactory(configuration);
		var accountRepository = new AccountRepository(connectionFactory);

		// Act
		var account = await accountRepository.GetAccountByIdAsync(MockedAccount.ValidId);

		// Assert
		account.Should().NotBeNull();
		account.Id.Should().Be(MockedAccount.ValidId);
	}

	[Fact(DisplayName = "GetAccountByIdAsync should throw InvalidOperationException when an invalid ID is provided")]
	public async Task GetAccountByIdAsync_ShouldThrowInvalidOperationExceptionWhenInvalidIdProvided()
	{
		// Arrange
		var configuration = TestConfiguration.CreateSqlServerConfiguration();
		var connectionFactory = new SqlConnectionFactory(configuration);

		var accountRepository = new AccountRepository(connectionFactory);
		var invalidId = Guid.Empty;

		// Act
		Func<Task> act = () => accountRepository.GetAccountByIdAsync(invalidId);

		// Assert
		await act.Should().ThrowAsync<InvalidOperationException>();
	}

	
	[Theory(DisplayName = "UpdateAccountStatusAsync should persist the account status")]
	[InlineData(AccountStatus.Active)]
	[InlineData(AccountStatus.Suspended)]
	[InlineData(AccountStatus.Inactive)]
	[InlineData(AccountStatus.Unknown)]
	public async Task UpdateAccountStatusAsync_ShouldPersistAccountStatus(AccountStatus expectedStatus)
	{
		// Arrange
		var configuration = TestConfiguration.CreateSqlServerConfiguration();
		var connectionFactory = new SqlConnectionFactory(configuration);

		var accountRepository = new AccountRepository(connectionFactory);		

		// Act
		await accountRepository.UpdateAccountStatusAsync(MockedAccount.ValidId, expectedStatus);

		// Assert
		var updatedAccount = await accountRepository.GetAccountByIdAsync(MockedAccount.ValidId);
		updatedAccount.AccountStatus.Should().Be(expectedStatus);
	}
}