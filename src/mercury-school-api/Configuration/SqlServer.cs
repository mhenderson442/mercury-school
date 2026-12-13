namespace MercurySchoolApi.Configuration;

public class SqlServer
{
	/// <summary>
	/// Gets or sets the connection timeout, in seconds.
	/// </summary>
	public int ConnectTimeout { get; set; } = 30;

	/// <summary>
	/// Gets or sets the data source.
	/// </summary>
	public string DataSource { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets a value indicating whether encryption is enabled.
	/// </summary>
	public bool Encrypt { get; set; } = true;

	/// <summary>
	/// Gets or sets the name of the initial database catalog.
	/// </summary>
	public string InitialCatalog { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets the password.
	/// </summary>
	public string Password { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets whether the server certificate is trusted for SQL Server connections.
	/// </summary>
	/// <remarks>Disabling certificate validation is insecure and should only be used for development or
	/// testing.</remarks>
	public bool TrustServerCertificate { get; set; } = true;

	/// <summary>
	/// Gets or sets the identifier of the user.
	/// </summary>
	public string UserId { get; set; } = string.Empty;
}
