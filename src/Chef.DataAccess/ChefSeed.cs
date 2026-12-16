using Chef.Business.Builders;
using Chef.Business.Domain;
namespace Chef.DataAccess;

internal static class ChefSeed
{
    public static ChefData Create()
    {
        var catalog = new List<SaladIngredient>
        {
            new Vegetable { Name = "Помидоры", WeightGrams = 200, CaloriesPer100Grams = 18, CutStyle = "дольками" },
            new Vegetable { Name = "Огурцы", WeightGrams = 150, CaloriesPer100Grams = 15, CutStyle = "полукружьями" },
            new Vegetable { Name = "Болгарский перец", WeightGrams = 100, CaloriesPer100Grams = 27, CutStyle = "соломкой" },
            new Vegetable { Name = "Репчатый лук", WeightGrams = 30, CaloriesPer100Grams = 40, CutStyle = "тонкими полукольцами" },
            new SaladDressing { Name = "Подсолнечное масло", WeightGrams = 10, CaloriesPer100Grams = 884, BaseType = "подсолнечное масло" }
        };
        var builder = new SaladBuilder();
        builder.SetDishName("Овощной салат");
        builder.AddIngredients(catalog);
        return new ChefData { Catalog = catalog, Salads = new List<Salad> { builder.Build() } };
    }
}
