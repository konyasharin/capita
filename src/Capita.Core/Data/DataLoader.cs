using System.Text.Json;
using Capita.Core.Model;

namespace Capita.Core.Data;

public static class DataLoader
{
    private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
            ReadCommentHandling = JsonCommentHandling.Skip,
            AllowTrailingCommas = true
        };

    private static readonly string DataDir = FindDataDir();
    
    static string FindDataDir()
    {
        var dir = AppContext.BaseDirectory;
        while (dir != null && !Directory.Exists(Path.Combine(dir, "data")))
            dir = Directory.GetParent(dir)?.FullName;
        if (dir == null)
            throw new DirectoryNotFoundException("Not found data directory from " + AppContext.BaseDirectory);
        return Path.Combine(dir, "data");
    }
    
    static T LoadJson<T>(string path)
    {
        if (!path.EndsWith(".json")) throw new FileNotFoundException("File must end with '.json'");
        string jsonString = File.ReadAllText(path);
        var data = JsonSerializer.Deserialize<T>(jsonString, JsonOptions);
        if (data == null) throw new Exception("File is empty");
        return data;
    }

    static string[] GetFilesByExtension(string folder, string extension)
    {
        return Directory.GetFiles(folder,$"*.{extension}");
    }

    static string[] GetFolders(string path)
    {
        return Directory.GetDirectories(path);
    }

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
    
    static Dictionary<string, T> MergingJsonFiles<T>(string folder) where T : IHasId
    {
        var files = GetFilesByExtension(folder, "json");

        List<T> data = [];
        data.AddRange(files.Select(LoadJson<T>));
        
        return data.ToDictionary(elem => elem.Id);
    }
    
    public static Dictionary<string, Product> LoadProducts()
    {
        return MergingJsonFiles<Product>($"{DataDir}/products");
    }

    public static Dictionary<string, Building> LoadBuildings()
    {
        return MergingJsonFiles<Building>($"{DataDir}/buildings");
    }

    public static Dictionary<string, Region> LoadRegions()
    {
        return MergingJsonFiles<Region>($"{DataDir}/regions");
    }

    public static Dictionary<string, Scenario> LoadScenarios()
    {
        return MergingJsonFiles<Scenario>(GetFolders($"{DataDir}/scenarios"));
    }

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

    public static Config LoadConfig()
    {
        return LoadJson<Config>($"{DataDir}/config.json");
    }
}