using Capita.Core.Data;
using Capita.Core.Model;

var world = new World(
    DataLoader.LoadConfig(),
    DataLoader.LoadBuildings(),
    DataLoader.LoadProducts(),
    DataLoader.LoadCountries("2015"),
    DataLoader.LoadRegions(),
    20150101
);

Console.WriteLine($"World: {world.Regions.Count} regions, {world.Products.Count} products, {world.Buildings.Count} buildings, scale={world.CapacityScale}, tick={world.TickCount}");

var m = world.Regions["moscow"];
Console.WriteLine($"moscow: owner={m.CountryId} | def: grain_suit={m.Def.CropSuitability.GetValueOrDefault("grain")} | state: pop={m.State.Population:N0}, services_office={m.State.Buildings.GetValueOrDefault("services_office")}");
