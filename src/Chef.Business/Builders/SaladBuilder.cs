using Chef.Business.Domain;
using Chef.Business.Interfaces;
namespace Chef.Business.Builders;

public sealed class SaladBuilder : ISaladBuilder
{
    private readonly List<SaladIngredient> _ingredients = new();
    private string _dishName = "Фирменный салат";
    public void SetDishName(string dishName) => _dishName = dishName.Trim();
    public void AddIngredient(SaladIngredient ingredient)
    {
        ArgumentNullException.ThrowIfNull(ingredient);
        ingredient.EnsureValid();
        _ingredients.Add(ingredient.CopyWithWeight(ingredient.WeightGrams));
    }
    public void AddIngredients(IEnumerable<SaladIngredient> ingredients)
    {
        ArgumentNullException.ThrowIfNull(ingredients);
        foreach (var ingredient in ingredients) AddIngredient(ingredient);
    }
    public Salad Build()
    {
        var salad = new Salad { DishName = _dishName, Ingredients = _ingredients.ToList() };
        salad.EnsureValid();
        Reset();
        return salad;
    }
    public void Reset() { _ingredients.Clear(); _dishName = "Фирменный салат"; }
}
