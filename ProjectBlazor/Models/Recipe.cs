using System.ComponentModel.DataAnnotations;

namespace ProjectBlazor.Models;

public class Recipe
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Введите название")]
    [StringLength(100)]
    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public List<Ingredient> Ingredients { get; set; } = new();

    public Recipe Clone() => new()
    {
        Id = Id,
        Title = Title,
        Description = Description,
        Ingredients = Ingredients
            .Select(i => new Ingredient { Name = i.Name, Quantity = i.Quantity, Unit = i.Unit })
            .ToList()
    };
}
