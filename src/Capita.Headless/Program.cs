using Capita.Core.Data;
using Capita.Core.Model;

const string scenarioId = "2015";
const int seed = 20150101;

var world = new World(
    DataLoader.LoadConfig(),
    DataLoader.LoadScenario(scenarioId),
    DataLoader.LoadProducts(),
    DataLoader.LoadBuildings(),
    DataLoader.LoadRegions(scenarioId),
    DataLoader.LoadCountries(scenarioId),
    seed
);

Console.WriteLine($"World: {world.Regions.Count} regions, {world.Countries.Count} countries, " +
                  $"{world.Products.Count} products, scale={world.CapacityScale}, tick={world.TickCount}");

var moscow = world.Regions["moscow"];
Console.WriteLine($"moscow: control=[{string.Join(", ", moscow.Control.Select(c => $"{c.Key}:{c.Value}"))}] " +
                  $"grain_suit={moscow.CropSuitability.GetValueOrDefault("grain")} pop={moscow.Population:N0} " +
                  $"services_office={moscow.Buildings.GetValueOrDefault("services_office")}");

var rus = world.Countries["rus"];
Console.WriteLine($"rus markets: {rus.Markets.Count} | steel price={rus.Markets["steel"].Price} stock={rus.Markets["steel"].Stock:N0} | " +
                  $"electricity stock={rus.Markets["electricity"].Stock}");
