using FluentAssertions;
using MercurySchoolApi.Models.Entities;

namespace MercurySchoolWebTest.Models.Entities;

public class PersonTests
{
	[Fact(DisplayName = "Constructor, when called with names, sets properties and generates ID")]
	public void Constructor_WhenCalledWithNames_SetsPropertiesAndGeneratesId()
	{
		var person = new Person("Ada", null, "Doe");

		person.Id.Should().NotBeEmpty();
		person.FirstName.Should().Be("Ada");
		person.MiddleName.Should().BeNull();
		person.LastName.Should().Be("Doe");
	}

	[Theory(DisplayName = "Constructor, when name is null or whitespace, throws ArgumentException")]
	[InlineData(null, null, "Doe")]
	[InlineData("Ada", null, null)]
	[InlineData("", null, "Doe")]
	[InlineData("Ada", " ", "Doe")]
	public void Constructor_WhenNameIsNullOrWhitespace_ThrowsArgumentException(string? firstName, string? middleName, string? lastName)
	{
		Action act = () =>
		{
			Person person = new(firstName!, middleName!, lastName!);
		};

		act.Should().Throw<ArgumentException>();
	}
}
