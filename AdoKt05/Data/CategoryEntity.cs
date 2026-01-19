using System.ComponentModel.DataAnnotations;

// ReSharper disable PropertyCanBeMadeInitOnly.Global
// ReSharper disable EntityFramework.ModelValidation.UnlimitedStringLength

namespace AdoKt05.Data;

public class CategoryEntity
{
	[Key] public required Guid Id { get; init; }
	public string Name { get; set; } = "";

	public ICollection<ProductEntity> ProductEntities { get; set; } = null!;
}
