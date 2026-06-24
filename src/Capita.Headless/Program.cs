using Capita.Core.Data;

var products = DataLoader.LoadProducts();
var buildings = DataLoader.LoadBuildings();
var regions = DataLoader.LoadRegions();
Console.WriteLine($"{products.Count} products, {buildings.Count} buildings, {regions.Count} regions");

var steel = products["steel"];
Console.WriteLine($"steel: price={steel.StartPrice} storable={steel.Storable} depletable={steel.Depletable}");
var mill = buildings["steel_mill"];
Console.WriteLine($"steel_mill: workers={mill.WorkersPerUnit} inputs=[{string.Join(", ", mill.Inputs.Select(kv => $"{kv.Key}x{kv.Value}"))}] outputs=[{string.Join(", ", mill.Outputs.Select(kv => $"{kv.Key}x{kv.Value}"))}]");
var kuban = regions["krasnodar-krai"];
Console.WriteLine($"krasnodar-krai: crop_suitability=[{string.Join(", ", kuban.CropSuitability.Select(kv => $"{kv.Key}={kv.Value}"))}]");
