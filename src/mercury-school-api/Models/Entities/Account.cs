namespace MercurySchoolApi.Models.Entities;

using System.Text.Json.Serialization;

/// <summary>
/// Represents an account with a unique identifier and name.
/// </summary>
public sealed class Account : IEntity
{
	public const int MaxNameLength = 120;

	/// <summary>
	/// Initializes a new account with a generated identifier and the specified name.
	/// </summary>
	/// <param name="name">The name of the account.</param>
	public Account(string name)
		: this(Guid.NewGuid(), name)
	{
	}

	/// <summary>
	/// Initializes a new account with the specified ID and name.
	/// </summary>
	/// <param name="id">The account ID.</param>
	/// <param name="name">The account name.</param>
	/// <exception cref="ArgumentException">Thrown when <paramref name="id"/> is empty or <paramref name="name"/> is null, empty, or consists only of
	/// white-space characters.</exception>
	[JsonConstructor]
	public Account(Guid id, string name)
	{
		if (id == Guid.Empty)
		{
			throw new ArgumentException("Account ID cannot be empty.", nameof(id));
		}

		ArgumentException.ThrowIfNullOrWhiteSpace(name);
		if (name.Length > MaxNameLength)
		{
			throw new ArgumentException($"Account name cannot exceed {MaxNameLength} characters.", nameof(name));
		}

		Id = id;
		Name = name;
	}

	/// <summary>
	/// Gets the unique identifier for the account.
	/// </summary>
	public Guid Id { get; private set; }

	/// <summary>
	/// Gets the name.
	/// </summary>
	public string Name { get; private set; }
}