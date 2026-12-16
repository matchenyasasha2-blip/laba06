using Chef.Business.Domain;
namespace Chef.DataAccess;

internal static class ChefDataMigration
{
    public static ChefData Upgrade(ChefData previous)
    {
        var defaults = ChefSeed.Create();
        var oldDefaults = LegacyDefaults();
        bool IsOldDefault(SaladIngredient item) => oldDefaults.Any(old => Same(item, old));
        var catalog = previous.Catalog.Where(item => !IsOldDefault(item)).ToList();
        foreach (var ingredient in defaults.Catalog)
            if (!catalog.Any(x => x.Name.Equals(ingredient.Name, StringComparison.OrdinalIgnoreCase)))
                catalog.Add(ingredient);

        bool replacedDemo = false;
        var salads = new List<Salad>();
        foreach (var salad in previous.Salads)
        {
            // Меняем только нетронутый учебный пример. Пользовательские рецепты не переписываем.
            if (salad.DishName == "Витаминный салат" && salad.Ingredients.Count == 5 &&
                oldDefaults.All(old => salad.Ingredients.Count(item => Same(item, old)) == 1))
            {
                salads.Add(new Salad { Id = salad.Id, DishName = "Овощной салат",
                    Ingredients = defaults.Salads[0].Ingredients.Select(x => x.CopyWithWeight(x.WeightGrams)).ToList() });
                replacedDemo = true;
            }
            else salads.Add(salad);
        }
        if (!replacedDemo && !salads.Any(x => x.DishName == "Овощной салат")) salads.Insert(0, defaults.Salads[0]);
        return new ChefData { Version = 2, Catalog = catalog, Salads = salads };
    }

    private static bool Same(SaladIngredient a, SaladIngredient b) => a.GetType() == b.GetType() &&
        a.Name == b.Name && a.WeightGrams == b.WeightGrams && a.CaloriesPer100Grams == b.CaloriesPer100Grams &&
        a.GetDescription() == b.GetDescription();

    private static List<SaladIngredient> LegacyDefaults() => new()
    {
        new Vegetable { Name = "Руккола", WeightGrams = 40, CaloriesPer100Grams = 25, CutStyle = "рваными листьями" },
        new Vegetable { Name = "Морковь", WeightGrams = 80, CaloriesPer100Grams = 35, CutStyle = "тонкой соломкой" },
        new Vegetable { Name = "Редис", WeightGrams = 60, CaloriesPer100Grams = 19, CutStyle = "кружочками" },
        new Vegetable { Name = "Салат Романо", WeightGrams = 70, CaloriesPer100Grams = 17, CutStyle = "крупно" },
        new SaladDressing { Name = "Оливково-лимонная заправка", WeightGrams = 25, CaloriesPer100Grams = 580, BaseType = "оливковое масло" }
    };
}
