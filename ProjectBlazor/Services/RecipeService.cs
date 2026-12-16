using ProjectBlazor.Models;

namespace ProjectBlazor.Services;

public class RecipeService
{
    private readonly List<Recipe> _recipes = new();
    private int _nextId = 1;

    public RecipeService()
    {
        Save(new Recipe
        {
            Title = "Блины",
            Description = "Смешать ингредиенты, жарить на сковороде с двух сторон.",
            Ingredients =
            {
                new Ingredient { Name = "Мука", Quantity = 200, Unit = "г" },
                new Ingredient { Name = "Молоко", Quantity = 500, Unit = "мл" },
                new Ingredient { Name = "Яйцо", Quantity = 2, Unit = "шт" }
            }
        });
        Save(new Recipe
        {
            Title = "Омлет",
            Description = "Взбить яйца с молоком, посолить, жарить под крышкой.",
            Ingredients =
            {
                new Ingredient { Name = "Яйцо", Quantity = 3, Unit = "шт" },
                new Ingredient { Name = "Молоко", Quantity = 100, Unit = "мл" },
                new Ingredient { Name = "Соль", Quantity = 1, Unit = "щепотка" }
            }
        });
    }

    public IReadOnlyList<Recipe> GetAll() => _recipes.ToList();

    public Recipe? Get(int id) => _recipes.FirstOrDefault(r => r.Id == id);

    /// <summary>Поиск по ингредиентам: термины через запятую, рецепт должен содержать все.</summary>
    public IReadOnlyList<Recipe> SearchByIngredients(string? query)
    {
        if (string.IsNullOrWhiteSpace(query)) return GetAll();

        var terms = query.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        return _recipes
            .Where(r => terms.All(t => r.Ingredients.Any(i =>
                i.Name.Contains(t, StringComparison.CurrentCultureIgnoreCase))))
            .ToList();
    }

    public void Save(Recipe recipe)
    {
        recipe.Ingredients = recipe.Ingredients
            .Where(i => !string.IsNullOrWhiteSpace(i.Name)).ToList();

        if (recipe.Id == 0)
        {
            recipe.Id = _nextId++;
            _recipes.Add(recipe);
        }
        else
        {
            var index = _recipes.FindIndex(r => r.Id == recipe.Id);
            if (index >= 0) _recipes[index] = recipe;
        }
    }

    public void Delete(int id) => _recipes.RemoveAll(r => r.Id == id);
}
