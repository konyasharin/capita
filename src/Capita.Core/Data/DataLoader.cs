using System.Text.Json;
using Capita.Core.Model;

namespace Capita.Core.Data;

/// <summary>
/// Загрузка всех данных из папки data/ в объекты модели (System.Text.Json).
/// Путь к data/ ищется один раз вверх от папки сборки.
/// </summary>
public static class DataLoader
{
    /// <summary>Опции JSON: snake_case ↔ PascalCase, пропуск комментариев, висячие запятые.</summary>
    private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
            ReadCommentHandling = JsonCommentHandling.Skip,
            AllowTrailingCommas = true
        };

    /// <summary>Абсолютный путь к папке data/ (вычисляется один раз при первом обращении).</summary>
    private static readonly string DataDir = FindDataDir();

    /// <summary>Идёт вверх от папки исполняемого файла, пока не найдёт каталог, содержащий data/.</summary>
    static string FindDataDir()
    {
        var dir = AppContext.BaseDirectory;
        while (dir != null && !Directory.Exists(Path.Combine(dir, "data")))
            dir = Directory.GetParent(dir)?.FullName;
        if (dir == null)
            throw new DirectoryNotFoundException("Not found data directory from " + AppContext.BaseDirectory);
        return Path.Combine(dir, "data");
    }

    /// <summary>Читает один JSON-файл в объект T. Бросает, если файл не .json или пустой.</summary>
    static T LoadJson<T>(string path)
    {
        if (!path.EndsWith(".json")) throw new FileNotFoundException("File must end with '.json'");
        string jsonString = File.ReadAllText(path);
        var data = JsonSerializer.Deserialize<T>(jsonString, JsonOptions);
        if (data == null) throw new Exception("File is empty");
        return data;
    }

    /// <summary>Все файлы с заданным расширением в папке.</summary>
    static string[] GetFilesByExtension(string folder, string extension)
    {
        return Directory.GetFiles(folder,$"*.{extension}");
    }

    /// <summary>Список подпапок каталога.</summary>
    static string[] GetFolders(string path)
    {
        return Directory.GetDirectories(path);
    }

    /// <summary>Грузит все *.json из НЕСКОЛЬКИХ папок в один словарь по id (бросит при дублях id).</summary>
    static Dictionary<string, T> MergingJsonFiles<T>(string[] folders) where T : IHasId
    {
        List<string> files = [];
        foreach (string folder in folders)
        {
            files.AddRange(GetFilesByExtension(folder, "json"));
        }

        List<T> data = [];
        data.AddRange(files.Select(LoadJson<T>));

        return data.ToDictionary(elem => elem.Id);
    }

    /// <summary>Грузит все *.json из ОДНОЙ папки в словарь по id (бросит при дублях id).</summary>
    static Dictionary<string, T> MergingJsonFiles<T>(string folder) where T : IHasId
    {
        var files = GetFilesByExtension(folder, "json");

        List<T> data = [];
        data.AddRange(files.Select(LoadJson<T>));

        return data.ToDictionary(elem => elem.Id);
    }

    /// <summary>Определения товаров (data/products) по id.</summary>
    public static Dictionary<string, Product> LoadProducts()
    {
        return MergingJsonFiles<Product>($"{DataDir}/products");
    }

    /// <summary>Определения построек (data/buildings) по id.</summary>
    public static Dictionary<string, Building> LoadBuildings()
    {
        return MergingJsonFiles<Building>($"{DataDir}/buildings");
    }

    /// <summary>Определения регионов — вечная география (data/regions) по id.</summary>
    public static Dictionary<string, Region> LoadRegions()
    {
        return MergingJsonFiles<Region>($"{DataDir}/regions");
    }

    /// <summary>Глобальные параметры всех сценариев (data/scenarios/{id}/scenario.json) по id.</summary>
    public static Dictionary<string, Scenario> LoadScenarios()
    {
        return MergingJsonFiles<Scenario>(GetFolders($"{DataDir}/scenarios"));
    }

    /// <summary>Страны сценария: на каждую подпапку countries/{code} читает country.json + все regions/*.json.</summary>
    public static Dictionary<string, Country> LoadCountries(string scenarioId)
    {
        var countriesPath = $"{DataDir}/scenarios/{scenarioId}/countries";
        var countries = new Dictionary<string, Country>();

        foreach (var countryPath in GetFolders(countriesPath))
        {
            var meta = LoadJson<Country>($"{countryPath}/country.json");
            var regions = MergingJsonFiles<RegionState>($"{countryPath}/regions");
            countries.Add(meta.Id, new Country{ Id = meta.Id, Regions = regions });
        }

        return countries;
    }

    /// <summary>Глобальные константы модели (data/config.json).</summary>
    public static Config LoadConfig()
    {
        return LoadJson<Config>($"{DataDir}/config.json");
    }
}
