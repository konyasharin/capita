using System.Text.Json;
using Capita.Core.Model;

namespace Capita.Core.Data;

/// <summary>
/// Загрузка данных из папки data/ в объекты модели (System.Text.Json).
/// Контент (products/buildings/config) — глобальный; регионы и страны — из конкретного сценария.
/// </summary>
public static class DataLoader
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
    };

    /// <summary>Путь к data/ (вычисляется один раз, поиском вверх от папки сборки).</summary>
    private static readonly string DataDir = FindDataDir();

    private static string FindDataDir()
    {
        var dir = AppContext.BaseDirectory;
        while (dir != null && !Directory.Exists(Path.Combine(dir, "data")))
            dir = Directory.GetParent(dir)?.FullName;
        if (dir == null)
            throw new DirectoryNotFoundException("Not found data directory from " + AppContext.BaseDirectory);
        return Path.Combine(dir, "data");
    }

    private static T LoadJson<T>(string path)
    {
        if (!path.EndsWith(".json")) throw new FileNotFoundException("File must end with '.json'");
        var data = JsonSerializer.Deserialize<T>(File.ReadAllText(path), JsonOptions);
        if (data == null) throw new Exception("File is empty: " + path);
        return data;
    }

    /// <summary>Все *.json папки → словарь по id (бросит при дублях id).</summary>
    private static Dictionary<string, T> LoadFolder<T>(string folder) where T : IHasId
        => Directory.GetFiles(folder, "*.json").Select(LoadJson<T>).ToDictionary(x => x.Id);

    // --- глобальный контент ---

    /// <summary>Определения товаров (data/products) по id.</summary>
    public static Dictionary<string, Product> LoadProducts() => LoadFolder<Product>($"{DataDir}/products");

    /// <summary>Определения построек (data/buildings) по id.</summary>
    public static Dictionary<string, Building> LoadBuildings() => LoadFolder<Building>($"{DataDir}/buildings");

    /// <summary>Глобальные константы модели (data/config.json).</summary>
    public static Config LoadConfig() => LoadJson<Config>($"{DataDir}/config.json");

    // --- данные сценария ---

    /// <summary>Глобальные параметры сценария (data/scenarios/{id}/scenario.json).</summary>
    public static Scenario LoadScenario(string scenarioId)
        => LoadJson<Scenario>($"{DataDir}/scenarios/{scenarioId}/scenario.json");

    /// <summary>Регионы сценария (data/scenarios/{id}/regions) по id — цельные (гео + состояние + контроль).</summary>
    public static Dictionary<string, Region> LoadRegions(string scenarioId)
        => LoadFolder<Region>($"{DataDir}/scenarios/{scenarioId}/regions");

    /// <summary>Страны сценария (data/scenarios/{id}/countries) по id.</summary>
    public static Dictionary<string, Country> LoadCountries(string scenarioId)
        => LoadFolder<Country>($"{DataDir}/scenarios/{scenarioId}/countries");
}
