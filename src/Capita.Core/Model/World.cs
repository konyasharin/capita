namespace Capita.Core.Model;

/// <summary>
/// Игровой мир: определения + состояние, сшитые в рабочую структуру для симуляции.
/// Конструктор принимает уже загруженные данные (так мир тестируем без папки data),
/// сид RNG — параметр рантайма, а не данных.
/// </summary>
public sealed class World
{
    /// <summary>Определения построек по id (неизменяемы).</summary>
    public Dictionary<string, Building> Buildings { get; }

    /// <summary>Определения товаров по id (неизменяемы).</summary>
    public Dictionary<string, Product> Products { get; }

    /// <summary>Рантайм-регионы по id: склейка def + state + владелец.</summary>
    public Dictionary<string, WorldRegion> Regions { get; } = new();

    /// <summary>Масштаб единицы мощности (из Config): множитель выпуска/занятости/входов в тике.</summary>
    public int CapacityScale { get; }

    /// <summary>База в днях для стартового склада (из сценария).</summary>
    public int StartingStockDays { get; }

    /// <summary>Единственный источник случайности (детерминизм). Сид задаётся при создании мира.</summary>
    public Random Rng { get; }

    /// <summary>Сколько тиков (дней) симуляция уже прожила. Меняет только шаг тика.</summary>
    public int TickCount { get; private set; }

    /// <summary>Рынки: countryId → (productId → Market). Нац. рынок на каждый товар в каждой стране.</summary>
    public Dictionary<string, Dictionary<string, Market>> Markets { get; } = new();

    /// <summary>Собирает мир: сохраняет определения, склеивает регионы (def+state) и строит рынки.</summary>
    /// <param name="seed">Сид RNG (рантайм/сессия): фикс в тестах, random/игрок в игре.</param>
    public World(
        Config config,
        Scenario scenario,
        Dictionary<string, Building> buildings,
        Dictionary<string, Product> products,
        Dictionary<string, Country> countries,
        Dictionary<string, Region> regionsDefs,
        int seed
    ) {
        Buildings = buildings;
        Products = products;
        CapacityScale = config.CapacityScale;
        StartingStockDays = scenario.StartingStockDays;
        Rng = new Random(seed);
        TickCount = 0;

        BuildRegions(countries, regionsDefs);
        BuildMarkets(countries);
    }

    /// <summary>Склейка по id: Region-def + RegionState + владелец → WorldRegion в <see cref="Regions"/>.</summary>
    private void BuildRegions(Dictionary<string, Country> countries, Dictionary<string, Region> regionsDefs)
    {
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

    /// <summary>Создаёт по рынку на товар в каждой стране: цена = start_price, склад = дни × суточный выпуск (у нескладируемого 0).</summary>
    private void BuildMarkets(Dictionary<string, Country> countries)
    {
        foreach (var country in countries.Values)
        {
            var dailyDict = CalculateDailyProduction(country.Id);
            var countryMarkets = new Dictionary<string, Market>();

            foreach (var product in Products.Values)
            {
                var stock = product.Storable ? dailyDict.GetValueOrDefault(product.Id) * StartingStockDays : 0;
                var market = new Market { ProductId = product.Id, Price = product.StartPrice, Stock = stock };
                countryMarkets.Add(product.Id, market);
            }

            Markets.Add(country.Id, countryMarkets);
        }
    }

    /// <summary>Суточный выпуск каждого товара в стране одним проходом по постройкам всех её регионов. Ключ = id товара.</summary>
    private Dictionary<string, double> CalculateDailyProduction(string countryId)
    {
        var result = new Dictionary<string, double>();

        foreach (var region in Regions.Values.Where(region => region.CountryId == countryId))
        {
            foreach (var (buildingId, capacity) in region.State.Buildings)
            {
                var scaled = capacity * CapacityScale;
                foreach (var (productId, perLine) in Buildings[buildingId].Outputs)
                {
                    result[productId] = result.GetValueOrDefault(productId) + scaled * perLine;
                }
            }
        }

        return result;
    }
}
