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

    static string[] GetFilesByExtension(string folderPath, string extension)
    {
        return Directory.GetFiles(folderPath,$"*.{extension}");
    }

    static Dictionary<string, T> MergingJsonFiles<T>(string folderPath) where T : IHasId
    {
        var jsonFiles = GetFilesByExtension(folderPath, "json");

        return jsonFiles.Select(LoadJson<T>).ToDictionary(fileData => fileData.Id);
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
}