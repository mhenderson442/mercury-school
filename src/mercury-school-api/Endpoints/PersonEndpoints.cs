using MercurySchoolApi.Contracts.People;
using MercurySchoolApi.Contracts.Pagination;
using MercurySchoolApi.Models.Entities;
using MercurySchoolApi.Services;

namespace MercurySchoolApi.Endpoints;

/// <summary>
/// Provides endpoint mappings for person API operations.
/// </summary>
public static class PersonEndpoints
{
	private const int DefaultPageNumber = 1;
	private const int DefaultPageSize = 25;
	private const int MaximumPageSize = 100;

	/// <summary>
	/// Maps the person API endpoints.
	/// </summary>
	/// <param name="endpoints">The endpoint route builder.</param>
	/// <returns>The endpoint route builder with person endpoints registered.</returns>
	public static IEndpointRouteBuilder MapPersonEndpoints(this IEndpointRouteBuilder endpoints)
	{
		endpoints.MapPost("/api/person", CreatePersonAsync)
			.WithTags("People");

		endpoints.MapGet("/api/person", GetPeopleAsync)
			.WithTags("People");

		endpoints.MapGet("/api/person/{id:guid}", GetPersonByIdAsync)
			.WithTags("People");

		return endpoints;
	}

	private static async Task<IResult> GetPeopleAsync(
		IPersonService personService,
		CancellationToken cancellationToken,
		int? pageNumber = null,
		int? pageSize = null)
	{
		var requestedPageNumber = pageNumber ?? DefaultPageNumber;
		var requestedPageSize = pageSize ?? DefaultPageSize;

		if (requestedPageNumber < 1)
		{
			return Results.BadRequest("Page number must be greater than zero.");
		}

		if (requestedPageSize < 1)
		{
			return Results.BadRequest("Page size must be greater than zero.");
		}

		var effectivePageSize = Math.Min(requestedPageSize, MaximumPageSize);
		var people = await personService.GetPeopleAsync(
			requestedPageNumber,
			effectivePageSize,
			cancellationToken);

		return Results.Ok(people);
	}

	/// <summary>
	/// Retrieves a person by its unique identifier.
	/// </summary>
	/// <param name="id">The unique identifier of the person.</param>
	/// <param name="personService">The service used to retrieve person records.</param>
	/// <param name="cancellationToken">A token that cancels the operation.</param>
	/// <returns>An HTTP 200 result containing the person when found; otherwise, an HTTP 404 result.</returns>
	private static async Task<IResult> GetPersonByIdAsync(
		Guid id,
		IPersonService personService,
		CancellationToken cancellationToken)
	{
		var person = await personService.GetPersonByIdAsync(id, cancellationToken);
		return person is null ? Results.NotFound() : Results.Ok(person);
	}

	/// <summary>
	/// Creates a person using the supplied request information.
	/// </summary>
	/// <remarks>A middle name is optional, but it cannot contain only whitespace when supplied.</remarks>
	/// <param name="request">The person details to create.</param>
	/// <param name="personService">The service used to create the person.</param>
	/// <param name="cancellationToken">The token that can be used to cancel the operation.</param>
	/// <returns>A 201 Created result with the created person, or a 400 Bad Request result when the request or names are invalid.</returns>
	private static async Task<IResult> CreatePersonAsync(
		CreatePersonRequest? request,
		IPersonService personService,
		CancellationToken cancellationToken)
	{
		if (request is null ||
			string.IsNullOrWhiteSpace(request.FirstName) ||
			string.IsNullOrWhiteSpace(request.LastName) ||
			(request.MiddleName is not null &&
			 string.IsNullOrWhiteSpace(request.MiddleName)))
		{
			return Results.BadRequest("Names must not be empty or whitespace.");
		}

		var person = await personService.CreatePersonAsync(
			request.FirstName,
		    request.MiddleName,
			request.LastName,
			cancellationToken);

		return Results.Created($"/api/person/{person.Id}", person);
	}
}
