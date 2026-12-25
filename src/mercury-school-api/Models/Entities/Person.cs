using System.Text.Json.Serialization;

namespace MercurySchoolApi.Models.Entities;

/// <summary>
/// Represents a person who may be associated with one or more accounts.
/// </summary>
public sealed class Person : IEntity
{
	/// <summary>
	/// Initializes a person with a generated identifier and the specified names.
	/// </summary>
	/// <param name="firstName">The person's first name.</param>
	/// <param name="middleName">The person's middle name.</param>
	/// <param name="lastName">The person's last name.</param>
	public Person(string firstName, string? middleName, string lastName)
		: this(Guid.NewGuid(), firstName, middleName, lastName)
	{
	}

	/// <summary>
	/// Initializes a person with the specified identifier and names.
	/// </summary>
	/// <param name="id">The person's identifier.</param>
	/// <param name="firstName">The person's first name.</param>
	/// <param name="middleName">The person's middle name.</param>
	/// <param name="lastName">The person's last name.</param>
	[JsonConstructor]
	public Person(Guid id, string firstName, string? middleName, string lastName)
	{
		if (id == Guid.Empty)
		{
			throw new ArgumentException("Person ID cannot be empty.", nameof(id));
		}

		ArgumentException.ThrowIfNullOrWhiteSpace(firstName);
		
		if (middleName is not null)
		{
			ArgumentException.ThrowIfNullOrWhiteSpace(middleName);
		}
		
		ArgumentException.ThrowIfNullOrWhiteSpace(lastName);

		Id = id;
		FirstName = firstName;
		LastName = lastName;
		MiddleName = middleName;
	}

	/// <summary>
	/// Gets the person's identifier.
	/// </summary>
	public Guid Id { get; private set; }

	/// <summary>
	/// Gets the person's first name.
	/// </summary>
	public string FirstName { get; private set; }

	/// <summary>
	/// 
	/// </summary>
	public string? MiddleName { get; private set; }

	/// <summary>
	/// Gets the person's last name.
	/// </summary>
	public string LastName { get; private set; }

	public string Name => string.IsNullOrWhiteSpace(MiddleName)
		? $"{FirstName} {LastName}"
		: $"{FirstName} {MiddleName[0]}. {LastName}";
}
