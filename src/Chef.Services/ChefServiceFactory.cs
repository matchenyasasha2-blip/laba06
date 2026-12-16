using Chef.DataAccess;
using Chef.Services.Contracts;
namespace Chef.Services;

public static class ChefServiceFactory
{
    public static IChefService Create(string? dataFile = null)
    {
        dataFile ??= Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ChefLab6", "chef.json");
        return new ChefService(new JsonChefRepository(dataFile));
    }
}
