using Chef.Business.Domain;
using Chef.Business.Validation;
namespace Chef.DataAccess;

public sealed class ChefData
{
    public int Version { get; init; } = 2;
    public List<SaladIngredient> Catalog { get; init; } = new();
    public List<Salad> Salads { get; init; } = new();
    public void EnsureValid()
    {
        if (Version is not (1 or 2) || Catalog is null || Salads is null)
            throw new BusinessValidationException("Формат файла данных не поддерживается.");
        if (Catalog.Any(x => x is null) || Salads.Any(x => x is null))
            throw new BusinessValidationException("В файле данных найдены пустые записи.");
        if (Catalog.Select(x => x.Id).Distinct().Count() != Catalog.Count || Salads.Select(x => x.Id).Distinct().Count() != Salads.Count)
            throw new BusinessValidationException("В файле данных повторяются идентификаторы.");
        foreach (var ingredient in Catalog) ingredient.EnsureValid();
        foreach (var salad in Salads) salad.EnsureValid();
    }
}

public interface IChefRepository
{
    ChefData Load();
    void Save(ChefData data);
}
