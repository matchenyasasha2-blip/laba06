using Chef.Business.Validation;
namespace Chef.Business.Domain;

public sealed class Vegetable : SaladIngredient
{
    public string CutStyle { get; init; } = "кубиками";
    public override string Category => "Овощ";
    public override string GetDescription() => $"Нарезка: {CutStyle}";
    public override SaladIngredient CopyWithWeight(decimal weightGrams, bool preserveId = false) => new Vegetable
    {
        Id = preserveId ? Id : Guid.NewGuid(), Name = Name, WeightGrams = weightGrams,
        CaloriesPer100Grams = CaloriesPer100Grams, CutStyle = CutStyle
    };
    protected override IEnumerable<BusinessRule> GetRules() => base.GetRules().Append(
        new("Укажите способ нарезки (до 100 символов).", () => !string.IsNullOrWhiteSpace(CutStyle) && CutStyle.Length <= 100));
}
