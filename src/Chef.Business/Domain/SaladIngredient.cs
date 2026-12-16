using System.Text.Json.Serialization;
using Chef.Business.Validation;
namespace Chef.Business.Domain;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "$kind")]
[JsonDerivedType(typeof(Vegetable), "fresh")]
[JsonDerivedType(typeof(SaladDressing), "dressing")]
public abstract class SaladIngredient : BusinessObject, IComparable<SaladIngredient>
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Name { get; init; } = "";
    public decimal WeightGrams { get; init; }
    public decimal CaloriesPer100Grams { get; init; }
    public decimal Calories => WeightGrams * CaloriesPer100Grams / 100m;
    public abstract string Category { get; }
    public abstract string GetDescription();
    public abstract SaladIngredient CopyWithWeight(decimal weightGrams, bool preserveId = false);
    public int CompareTo(SaladIngredient? other) => other is null ? 1 : Calories.CompareTo(other.Calories);
    public override string ToString() => $"{Name}: {WeightGrams:0.##} г, {Calories:0.##} ккал. {GetDescription()}";

    protected override IEnumerable<BusinessRule> GetRules()
    {
        yield return new("Укажите название ингредиента (до 100 символов).", () => !string.IsNullOrWhiteSpace(Name) && Name.Length <= 100);
        yield return new("Масса должна быть больше нуля и не превышать 100000 г.", () => WeightGrams is > 0 and <= 100000m);
        yield return new("Калорийность на 100 г должна быть от 0 до 10000 ккал.", () => CaloriesPer100Grams is >= 0 and <= 10000m);
    }
}
