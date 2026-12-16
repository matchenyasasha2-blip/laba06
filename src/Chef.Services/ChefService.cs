using System.Text;
using Chef.Business.Builders;
using Chef.Business.Domain;
using Chef.Business.Validation;
using Chef.DataAccess;
using Chef.Services.Contracts;
namespace Chef.Services;

public sealed class ChefService(IChefRepository repository) : IChefService
{
    // Все сервисы в одном процессе используют последовательные операции чтения/изменения/сохранения.
    private static readonly object Gate = new();
    private T Access<T>(Func<ChefData, T> operation, bool save = false)
    {
        lock (Gate)
        {
            try
            {
                var data = repository.Load();
                var result = operation(data);
                if (save) repository.Save(data);
                return result;
            }
            catch (Exception ex) when (ex is BusinessValidationException or IOException or UnauthorizedAccessException)
            {
                throw new ChefServiceException(ex.Message, ex);
            }
        }
    }
    private static Salad Salad(ChefData data, Guid id) => data.Salads.SingleOrDefault(x => x.Id == id)
        ?? throw new BusinessValidationException("Салат не найден.");
    private static IngredientRow Row(SaladIngredient x) => new(x.Id, x.Name, x.Category, x.WeightGrams, x.CaloriesPer100Grams, x.Calories, x.GetDescription());
    public IReadOnlyList<SaladOption> GetSalads() => Access(data => data.Salads.Select(x => new SaladOption(x.Id, x.DishName)).ToList());
    public IReadOnlyList<IngredientRow> GetCatalog() => Access(data => data.Catalog.Select(Row).ToList());
    public SaladDetails GetSalad(Guid saladId) => Access(data =>
    {
        var salad = Salad(data, saladId);
        return new SaladDetails(salad.Id, salad.DishName, salad.GetTotalWeightGrams(), salad.GetTotalCalories(),
            salad.GetCaloriesPer100Grams(), salad.Ingredients.Select(Row).ToList());
    });
    public Guid CreateSalad(string name) => Access(data =>
    {
        var builder = new SaladBuilder();
        builder.SetDishName(name);
        var salad = builder.Build();
        data.Salads.Add(salad);
        return salad.Id;
    }, true);
    public void RenameSalad(Guid saladId, string name) => Access(data =>
    {
        var salad = Salad(data, saladId);
        salad.DishName = name.Trim();
        salad.EnsureValid();
        return true;
    }, true);
    public Guid AddCatalogIngredient(NewIngredientRequest q) => Access(data =>
    {
        SaladIngredient ingredient = q.Kind switch
        {
            IngredientKind.Vegetable => new Vegetable { Name = q.Name.Trim(), WeightGrams = 100,
                CaloriesPer100Grams = q.CaloriesPer100Grams, CutStyle = q.CutStyle.Trim() },
            IngredientKind.Dressing => new SaladDressing { Name = q.Name.Trim(), WeightGrams = 100,
                CaloriesPer100Grams = q.CaloriesPer100Grams, BaseType = q.BaseType.Trim() },
            _ => throw new BusinessValidationException("Неизвестный тип ингредиента.")
        };
        ingredient.EnsureValid();
        data.Catalog.Add(ingredient);
        return ingredient.Id;
    }, true);
    public Guid AddIngredient(Guid saladId, Guid catalogIngredientId, decimal weightGrams) => Access(data =>
    {
        var catalogItem = data.Catalog.SingleOrDefault(x => x.Id == catalogIngredientId)
            ?? throw new BusinessValidationException("Ингредиент не найден в каталоге.");
        var portion = catalogItem.CopyWithWeight(weightGrams);
        portion.EnsureValid();
        Salad(data, saladId).Ingredients.Add(portion);
        return portion.Id;
    }, true);
    public void ChangeWeight(Guid saladId, Guid ingredientId, decimal weightGrams) => Access(data =>
    {
        var salad = Salad(data, saladId);
        int index = salad.Ingredients.FindIndex(x => x.Id == ingredientId);
        if (index < 0) throw new BusinessValidationException("Ингредиент не найден в салате.");
        var replacement = salad.Ingredients[index].CopyWithWeight(weightGrams, preserveId: true);
        replacement.EnsureValid();
        salad.Ingredients[index] = replacement;
        return true;
    }, true);
    public void RemoveIngredient(Guid saladId, Guid ingredientId) => Access(data =>
    {
        if (Salad(data, saladId).Ingredients.RemoveAll(x => x.Id == ingredientId) == 0)
            throw new BusinessValidationException("Ингредиент не найден в салате.");
        return true;
    }, true);
    public void SortByCalories(Guid saladId) => Access(data => { Salad(data, saladId).SortByCalories(); return true; }, true);
    public IReadOnlyList<IngredientRow> FindVegetables(Guid saladId, decimal minCalories, decimal maxCalories) =>
        Access(data => Salad(data, saladId).FindVegetablesByCalorieRange(minCalories, maxCalories).Select(Row).ToList());
    public string ExportRecipe(Guid saladId) => Access(data =>
    {
        var salad = Salad(data, saladId);
        var text = new StringBuilder();
        text.AppendLine(salad.DishName);
        text.AppendLine($"Общая масса: {salad.GetTotalWeightGrams():0.##} г");
        text.AppendLine($"Общая калорийность: {salad.GetTotalCalories():0.##} ккал");
        text.AppendLine($"На 100 г салата: {salad.GetCaloriesPer100Grams():0.##} ккал");
        text.AppendLine();
        foreach (var ingredient in salad.Ingredients) text.AppendLine(ingredient.ToString());
        return text.ToString();
    });
}
