using MercurySchoolApi.Contracts.Accounts;
using MercurySchoolApi.Models.Entities;
using MercurySchoolApi.Services;

namespace MercurySchoolApi.Endpoints;

/// <summary>
/// Provides endpoint mappings for account API operations.
/// </summary>
/// <remarks>Registers account routes for the application.</remarks>
public static class AccountEndpoints
{
	/// <summary>
	/// Maps the account API endpoints.
	/// </summary>
	/// <remarks>Registers GET and POST operations for the account API.</remarks>
	/// <param name="endpoints">The endpoint route builder used to register the account routes.</param>
	/// <returns>The endpoint route builder with the account endpoints registered.</returns>
	public static IEndpointRouteBuilder MapAccountEndpoints(this IEndpointRouteBuilder endpoints)
	{
		endpoints.MapGet("/api/account", () => Results.BadRequest("Account ID is required."));
		endpoints.MapGet(
			"/api/account/{id:guid}",
			async (Guid id, IAccountService accountService, CancellationToken cancellationToken) =>
				await accountService.GetAccountByIdAsync(id, cancellationToken));


		endpoints.MapPost(
			"/api/account",
			(CreateAccountRequest? request) =>
			{
				if (request is null || string.IsNullOrWhiteSpace(request.Name))
				{
					return Results.BadRequest("A non-empty account name is required.");
				}

				if (request.Name.Length > Account.MaxNameLength)
				{
					return Results.BadRequest($"Account name cannot exceed {Account.MaxNameLength} characters.");
				}

				var account = new Account(request.Name);
				return Results.Created($"/api/account/{account.Id}", account);
			});

		return endpoints;
	}
}