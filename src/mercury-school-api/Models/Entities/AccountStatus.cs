namespace MercurySchoolApi.Models.Entities;

/// <summary>
/// Specifies the status of a user account.
/// </summary>
public enum AccountStatus
{
	/// <summary>
	/// The account status is unknown.
	/// </summary>
	Unknown = 0,
	
	/// <summary>
	/// The account is active.
	/// </summary>
	Active = 1,
	
	/// <summary>
	/// The account is suspended.
	/// </summary>
	Suspended = 2,
	
	/// <summary>
	/// The account is inactive.
	/// </summary>
	Inactive = 3
}
