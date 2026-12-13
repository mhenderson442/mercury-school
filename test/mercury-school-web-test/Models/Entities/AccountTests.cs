using MercurySchoolApi.Models.Entities;

namespace MercurySchoolWebTest.Models.Entities;

public class AccountTests
{
	[Fact(DisplayName = "Account constructor should throw ArgumentException when name is null or whitespace")]
	public void Constructor_WhenCalledWithNullName_ShouldThrowArgumentException()
	{
		// Arrange
		string name = null!;

		// Act & Assert
		Assert.Throws<ArgumentNullException>(() => new Account(name));
	}

	[Fact(DisplayName = "Account constructor should throw ArgumentException when name is whitespace")]
	public void Constructor_WhenCalledWithWhitespaceName_ShouldThrowArgumentException()
	{
		// Arrange
		var name = "   ";

		// Act & Assert
		Assert.Throws<ArgumentException>(() => new Account(name));
	}

}