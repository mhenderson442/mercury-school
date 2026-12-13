namespace MercurySchoolApi.Models.Entities;


public interface IEntity
{
	/// <summary>
	/// Gets or sets the unique identifier.
	/// </summary>
	Guid Id { get; }

	/// <summary>
	/// Gets or sets the name.
	/// </summary>
	string Name { get; }
}
