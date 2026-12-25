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
		endpoints.MapGet("/api/account", () => Results.BadRequest("Account ID is required."))
			.WithTags("Accounts");
		
		endpoints.MapGet(
			"/api/account/{id:guid}",
			async (Guid id, IAccountService accountService, CancellationToken cancellationToken) =>
				await accountService.GetAccountByIdAsync(id, cancellationToken))
			.WithTags("Accounts");

		endpoints.MapPatch("/api/account/{id:guid}", UpdateAccountStatusAsync)
			.WithTags("Accounts");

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
			})
			.WithTags("Accounts");


		return endpoints;
	}

	/// <summary>
	/// Updates the status of an account.
	/// </summary>
	/// <param name="id">The unique identifier of the account.</param>
	/// <param name="request">The request containing the new account status.</param>
	/// <param name="accountService">The service used to update the account status.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that represents the asynchronous operation. The result contains a no-content response when successful or a
	/// bad-request response when the status is invalid.</returns>
	private static async Task<IResult> UpdateAccountStatusAsync(
		Guid id,
		UpdateAccountStatusRequest request,
		IAccountService accountService,
		CancellationToken cancellationToken)
	{
		if (AccountStatusNotDefined(request))
		{
			return Results.BadRequest("The account status is invalid.");
		}

		await accountService.UpdateAccountStatusAsync(id, request.AccountStatus, cancellationToken);
		return Results.NoContent();
	}

	private static bool AccountStatusNotDefined(UpdateAccountStatusRequest request) => !Enum.IsDefined(request.AccountStatus);
}