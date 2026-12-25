using FluentAssertions;
using MercurySchoolApi.Models.Entities;

namespace MercurySchoolWebTest.Models.Entities;

/// <summary>
/// Contains tests for Account construction and initialization.
/// </summary>
public class AccountTests
{
	[Fact(DisplayName = "Account constructor should throw ArgumentException when name is null or whitespace")]
	public void Constructor_WhenCalledWithNullName_ShouldThrowArgumentException()
	{
		// Arrange
		string name = null!;

		// Act & Assert
		Action act = () =>
		{
			Account account = new(name);
		};

		act.Should().Throw<ArgumentNullException>();
	}

	[Fact(DisplayName = "Account constructor should throw ArgumentException when name is whitespace")]
	public void Constructor_WhenCalledWithWhitespaceName_ShouldThrowArgumentException()
	{
		// Arrange
		var name = "   ";

		// Act & Assert
		Action act = () =>
		{
			Account account = new(name);
		};

		act.Should().Throw<ArgumentException>();
	}

	[Fact]
	public void Constructor_WhenStatusProvided_SetsAccountStatus()
	{
		var status = AccountStatus.Suspended;

		var account = new Account(Guid.NewGuid(), "Test account", status);

		account.AccountStatus.Should().Be(status);
	}
}