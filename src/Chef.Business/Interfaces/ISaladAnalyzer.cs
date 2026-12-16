using Chef.Business.Domain;
namespace Chef.Business.Interfaces;

public interface ISaladAnalyzer
{
    decimal GetTotalWeightGrams();
    decimal GetTotalCalories();
    void SortByDefault();
    void SortByCalories();
    IReadOnlyList<Vegetable> FindVegetablesByCalorieRange(decimal minCalories, decimal maxCalories);
}
