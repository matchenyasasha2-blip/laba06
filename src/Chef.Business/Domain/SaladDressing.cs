using Chef.Business.Validation;
namespace Chef.Business.Domain;

public sealed class SaladDressing : SaladIngredient
{
    public string BaseType { get; init; } = "растительное масло";
    public override string Category => "Заправка";
    public override string GetDescription() => $"Основа: {BaseType}";
    protected override IEnumerable<BusinessRule> GetRules() => base.GetRules().Append(
        new("Укажите основу заправки (до 100 символов).", () => !string.IsNullOrWhiteSpace(BaseType) && BaseType.Length <= 100));
    public override SaladIngredient CopyWithWeight(decimal weightGrams, bool preserveId = false) => new SaladDressing
    {
        Id = preserveId ? Id : Guid.NewGuid(), Name = Name, WeightGrams = weightGrams,
        CaloriesPer100Grams = CaloriesPer100Grams, BaseType = BaseType
    };
}
