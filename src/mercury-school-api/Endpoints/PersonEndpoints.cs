using MercurySchoolApi.Contracts.People;
using MercurySchoolApi.Models.Entities;
using MercurySchoolApi.Services;

namespace MercurySchoolApi.Endpoints;

/// <summary>
/// Provides endpoint mappings for person API operations.
/// </summary>
public static class PersonEndpoints
{
	/// <summary>
	/// Maps the person API endpoints.
	/// </summary>
	/// <param name="endpoints">The endpoint route builder.</param>
	/// <returns>The endpoint route builder with person endpoints registered.</returns>
	public static IEndpointRouteBuilder MapPersonEndpoints(this IEndpointRouteBuilder endpoints)
	{
		endpoints.MapPost("/api/person", CreatePersonAsync);

		return endpoints;
	}

	private static async Task<IResult> CreatePersonAsync(
		CreatePersonRequest? request,
		IPersonService personService,
		CancellationToken cancellationToken)
	{
		if (request is null ||
			string.IsNullOrWhiteSpace(request.FirstName) ||
			string.IsNullOrWhiteSpace(request.LastName))
		{
			return Results.BadRequest("A non-empty first and last name are required.");
		}

		var person = await personService.CreatePersonAsync(
			request.FirstName,
		    request.MiddleName,
			request.LastName,
			cancellationToken);

		return Results.Created($"/api/person/{person.Id}", person);
	}
}
