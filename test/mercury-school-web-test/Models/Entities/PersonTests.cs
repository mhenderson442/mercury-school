using MercurySchoolApi.Models.Entities;

namespace MercurySchoolWebTest.Models.Entities;

public class PersonTests
{
	[Fact]
	public void Constructor_WhenCalledWithNames_SetsPropertiesAndGeneratesId()
	{
		var person = new Person("Ada", null, "Lovelace");

		Assert.NotEqual(Guid.Empty, person.Id);
		Assert.Equal("Ada", person.FirstName);
		Assert.Equal(null, person.MiddleName);
		Assert.Equal("Lovelace", person.LastName);
	}

	[Theory]
	[InlineData(null, null, "Lovelace")]
	[InlineData("Ada", null, null)]
	[InlineData("", null, "Lovelace")]
	[InlineData("Ada", " ", "Lovelace")]
	public void Constructor_WhenNameIsNullOrWhitespace_ThrowsArgumentException(string? firstName, string? middleName, string? lastName)
	{
		Assert.ThrowsAny<ArgumentException>(() => new Person(firstName!, middleName!, lastName!));
	}
}
