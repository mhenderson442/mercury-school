using MercurySchoolApi.Models.Entities;

namespace MercurySchoolWebTest.TestHelpers.MockedEntities;

internal static class MockedAccount
{
	/// <summary>
	/// Gets a test account.
	/// </summary>
	public static readonly Account TestAccount = new("Test account");

	/// <summary>
	/// Gets the test account identifier.
	/// </summary>
	public static Guid TestAccountId => TestAccount.Id;

	/// <summary>
	/// Gets a predefined valid GUID.
	/// </summary>
	public static Guid ValidId => Guid.Parse("A48FAB69-7D79-475F-B94B-7FBBADEC16C9");

}