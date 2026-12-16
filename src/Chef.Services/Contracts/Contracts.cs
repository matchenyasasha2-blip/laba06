namespace Chef.Services.Contracts;

public enum IngredientKind { Vegetable, Dressing }
public sealed record SaladOption(Guid Id, string Name);
public sealed record IngredientRow(Guid Id, string Name, string Category, decimal WeightGrams,
    decimal CaloriesPer100Grams, decimal Calories, string Description);
public sealed record SaladDetails(Guid Id, string Name, decimal TotalWeightGrams, decimal TotalCalories,
    decimal CaloriesPer100Grams, IReadOnlyList<IngredientRow> Ingredients);
public sealed record NewIngredientRequest(IngredientKind Kind, string Name, decimal CaloriesPer100Grams,
    string CutStyle, string BaseType);

public interface IChefService
{
    IReadOnlyList<SaladOption> GetSalads();
    IReadOnlyList<IngredientRow> GetCatalog();
    SaladDetails GetSalad(Guid saladId);
    Guid CreateSalad(string name);
    void RenameSalad(Guid saladId, string name);
    Guid AddCatalogIngredient(NewIngredientRequest request);
    Guid AddIngredient(Guid saladId, Guid catalogIngredientId, decimal weightGrams);
    void ChangeWeight(Guid saladId, Guid ingredientId, decimal weightGrams);
    void RemoveIngredient(Guid saladId, Guid ingredientId);
    void SortByCalories(Guid saladId);
    IReadOnlyList<IngredientRow> FindVegetables(Guid saladId, decimal minCalories, decimal maxCalories);
    string ExportRecipe(Guid saladId);
}

public sealed class ChefServiceException(string message, Exception? inner = null) : Exception(message, inner);
