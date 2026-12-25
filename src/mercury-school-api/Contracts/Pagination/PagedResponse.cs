namespace MercurySchoolApi.Contracts.Pagination;

/// <summary>
/// Represents one page of results and its paging metadata.
/// </summary>
/// <typeparam name="T">The item type.</typeparam>
/// <param name="Items">The items in the current page.</param>
/// <param name="PageNumber">The one-based page number.</param>
/// <param name="PageSize">The maximum number of items requested for the page.</param>
/// <param name="TotalCount">The total number of matching items across all pages.</param>
public sealed record PagedResponse<T>(
	IReadOnlyList<T> Items,
	int PageNumber,
	int PageSize,
	int TotalCount);
