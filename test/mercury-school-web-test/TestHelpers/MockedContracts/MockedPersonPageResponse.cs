using MercurySchoolApi.Contracts.Pagination;
using MercurySchoolApi.Models.Entities;
using MercurySchoolWebTest.TestHelpers.MockedEntities;

namespace MercurySchoolWebTest.TestHelpers.MockedContracts;

internal class MockedPersonPageResponse
{

	/// <summary>
	/// Creates a mocked paged response containing people.
	/// </summary>
	/// <param name="pageNumber">The page number.</param>
	/// <param name="pageSize">The page size.</param>
	/// <param name="totalCount">The number of people to include.</param>
	/// <returns>A paged response containing the mocked people.</returns>
	internal static PagedResponse<Person> CreateMockedPersonPageResponse(int pageNumber = 1, int pageSize = 25, int totalCount = 5)
	{
		var people = MockedPersonPageResponse.CreateMockedPeopleList(totalCount	);

		var pagedResponse = new PagedResponse<Person>(people, pageNumber, pageSize, people.Count);
		
		return pagedResponse;
	}

	/// <summary>
	/// Creates a list of mocked people.
	/// </summary>
	/// <remarks>The first person is <see cref="MockedPerson.TestPerson"/>. Additional people have unique
	/// identifiers and generated names.</remarks>
	/// <param name="totalCount">The number of people in the returned list.</param>
	/// <returns>A list containing the requested number of mocked people.</returns>
	internal static List<Person> CreateMockedPeopleList(int totalCount = 5)
	{
		var mockedPerson = MockedPerson.TestPerson;

		var people = new List<Person>
		{
			mockedPerson
		};

		for (int i = 0; i < totalCount - 1; i++)
		{
			people.Add(new Person(Guid.NewGuid(), $"FirstName{i + 1}", null, $"LastName{i + 1}"));
		}

		return people;
	}
}