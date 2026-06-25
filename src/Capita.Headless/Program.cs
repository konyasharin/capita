using Capita.Core.Data;
using Capita.Core.Model;

var world = new World(
    DataLoader.LoadConfig(),
    DataLoader.LoadScenarios()["2015"],
    DataLoader.LoadBuildings(),
    DataLoader.LoadProducts(),
    DataLoader.LoadCountries("2015"),
    DataLoader.LoadRegions(),
    20150101
);

Console.WriteLine($"World: {world.Regions.Count} regions, scale={world.CapacityScale}, stock_days={world.StartingStockDays}, tick={world.TickCount}");

var rus = world.Markets["rus"];
Console.WriteLine($"markets[rus]: {rus.Count}");
Console.WriteLine($"steel:       price={rus["steel"].Price} stock={rus["steel"].Stock:N0}");
Console.WriteLine($"food:        price={rus["food"].Price} stock={rus["food"].Stock:N0}");
Console.WriteLine($"electricity: price={rus["electricity"].Price} stock={rus["electricity"].Stock} (non-storable → 0)");
