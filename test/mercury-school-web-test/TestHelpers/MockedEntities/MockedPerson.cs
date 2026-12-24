using MercurySchoolApi.Models.Entities;

namespace MercurySchoolWebTest.TestHelpers.MockedEntities;

internal static class MockedPerson
{
	/// <summary>
	/// Gets a test person instance.
	/// </summary>
	public static Person TestPerson = new(id: Guid.NewGuid(), firstName: "John", middleName: null, lastName: "UnitTest");

	/// <summary>
	/// Gets the identifier for a person with a valid name.
	/// </summary>
	public static Guid ValidNamePersonId => Guid.Parse("31B0DC87-172D-4481-9267-298CC56C4A8C"); 

	/// <summary>
	/// Gets a valid person identifier for a person without a middle name.
	/// </summary>
	public static Guid ValidNoMidddleNamePersonId => Guid.Parse("BFE263BA-F9A3-4A87-8E0D-8C4ECE1AC966"); 


}