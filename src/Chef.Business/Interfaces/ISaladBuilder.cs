using Chef.Business.Domain;
namespace Chef.Business.Interfaces;

public interface ISaladBuilder
{
    void SetDishName(string dishName);
    void AddIngredient(SaladIngredient ingredient);
    void AddIngredients(IEnumerable<SaladIngredient> ingredients);
    Salad Build();
    void Reset();
}
