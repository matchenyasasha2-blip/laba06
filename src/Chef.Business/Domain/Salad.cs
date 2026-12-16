using Chef.Business.Interfaces;
using Chef.Business.Validation;
namespace Chef.Business.Domain;

public sealed class Salad : BusinessObject, ISaladAnalyzer
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string DishName { get; set; } = "Фирменный салат";
    public List<SaladIngredient> Ingredients { get; init; } = new();
    public decimal GetTotalWeightGrams() => Ingredients.Sum(x => x.WeightGrams);
    public decimal GetTotalCalories() => Ingredients.Sum(x => x.Calories);
    public decimal GetCaloriesPer100Grams() => GetTotalWeightGrams() == 0 ? 0 : GetTotalCalories() / GetTotalWeightGrams() * 100m;
    public void SortByDefault() => Ingredients.Sort();
    public void SortByCalories() => Ingredients.Sort((left, right) => left.Calories.CompareTo(right.Calories));
    public IReadOnlyList<Vegetable> FindVegetablesByCalorieRange(decimal minCalories, decimal maxCalories)
    {
        if (minCalories < 0 || minCalories > maxCalories)
            throw new BusinessValidationException("Задайте диапазон: 0 ≤ минимум ≤ максимум.");
        return Ingredients.OfType<Vegetable>().Where(x => x.Calories >= minCalories && x.Calories <= maxCalories).ToList().AsReadOnly();
    }
    protected override IEnumerable<BusinessRule> GetRules()
    {
        yield return new("Укажите название салата (до 100 символов).", () => !string.IsNullOrWhiteSpace(DishName) && DishName.Length <= 100);
        yield return new("Список ингредиентов не должен быть пустым значением null.", () => Ingredients is not null);
        if (Ingredients is null) yield break;
        yield return new("В составе обнаружены повторяющиеся идентификаторы.", () => Ingredients.Where(x => x is not null).Select(x => x.Id).Distinct().Count() == Ingredients.Count);
        foreach (var ingredient in Ingredients)
        {
            yield return new("В составе обнаружен пустой ингредиент.", () => ingredient is not null);
            if (ingredient is null) continue;
            foreach (var error in ingredient.Validate()) yield return new(error, () => false);
        }
    }
}
