namespace Capita.Core.Model;

public sealed class World
{
    public Dictionary<string, Building> Buildings { get; }
    public Dictionary<string, Product> Products { get; }
    public Dictionary<string, WorldRegion> Regions { get; }
    public int CapacityScale { get; }
    public Random Rng { get; }
    public int TickCount { get; private set; }

    public World(
        Config config, 
        Dictionary<string, Building> buildings, 
        Dictionary<string, Product> products, 
        Dictionary<string, Country> countries, 
        Dictionary<string, Region> regionsDefs,
        int seed
    ) {
        Buildings = buildings;
        Products = products;
        CapacityScale = config.CapacityScale;
        Rng = new Random(seed);
        TickCount = 0;
        
        Regions = new();
        foreach (var country in countries.Values)
        {
            foreach (var regionState in country.Regions.Values)
            {
                Regions.Add(
                    regionState.Id, 
                    new WorldRegion
                    {
                        Def = regionsDefs[regionState.Id], 
                        State = regionState, 
                        CountryId = country.Id
                    }
                );
            }
        }
    }
}