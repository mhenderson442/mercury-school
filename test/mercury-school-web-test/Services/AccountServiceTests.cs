using FluentAssertions;
using MercurySchoolApi.Models.Entities;
using MercurySchoolApi.Repositories;
using MercurySchoolApi.Services;
using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Microsoft.AspNetCore.Mvc.Testing;
using Moq;

namespace MercurySchoolWebTest.Services;

public class AccountServiceTests
{
	[Fact(DisplayName = "GetAccountByIdAsync should return the sut with the requested ID")]
	public async Task GetAccountByIdAsync_ShouldReturnAccountWithRequestedId()
	{
		// Arrange
		var id = Guid.NewGuid();
		var expectedAccount = new Account(id, SampleAccountName);

		var accountRepository = new Mock<IAccountRepository>();
		accountRepository
			.Setup(repository => repository.GetAccountByIdAsync(id))
			.ReturnsAsync(expectedAccount);
		
		var accountService = new AccountService(accountRepository.Object);
		
		// Act
		var sut = await accountService.GetAccountByIdAsync(id, CancellationToken.None);
		
		// Assert
		sut.Should().NotBeNull();
		sut!.Id.Should().Be(id);

		sut.Name.Should().Be(expectedAccount.Name);
		accountRepository.Verify(repository => repository.GetAccountByIdAsync(id), Times.Once);
	}

	[Fact(DisplayName = "CreateAccountAsync should create a new account and return the created account with a valid ID")]
	public async Task CreateAccountAsync_ShouldCreateNewAccountAndReturnCreatedAccountWithValidId()
	{
		// Arrange
		var accountName = SampleAccountName;
		var expectedAccount = new Account(Guid.NewGuid(), accountName);
		var accountRepository = new Mock<IAccountRepository>();
		accountRepository
			.Setup(repository => repository.CreateAccountAsync(accountName))
			.ReturnsAsync(expectedAccount);

		var accountService = new AccountService(accountRepository.Object);

		// Act
		var sut = await accountService.CreateAccountAsync(accountName, CancellationToken.None);

		// Assert
		sut.Should().NotBeNull();
		sut!.Id.Should().NotBe(Guid.Empty);
		sut.Name.Should().Be(expectedAccount.Name);

		accountRepository.Verify(repository => repository.CreateAccountAsync(accountName), Times.Once);
	}

	private static string SampleAccountName => "Test Account";
}