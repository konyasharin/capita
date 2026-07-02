namespace Capita.Core.Model;

/// <summary>
/// Игровой мир: контент (products/buildings) + состояние (regions/countries) в одной рабочей структуре.
/// Регионы уже цельные (из сценария) — склейка def+state не нужна. Владение — в <see cref="Region.Control"/>.
/// Конструктор принимает уже загруженные данные (тестируемо); сид RNG — параметр рантайма.
/// </summary>
public sealed class World
{
    // --- контент (неизменяемый, общий для сценариев) ---
    /// <summary>Определения товаров по id.</summary>
    public IReadOnlyDictionary<string, Product> Products { get; }
    /// <summary>Определения построек по id.</summary>
    public IReadOnlyDictionary<string, Building> Buildings { get; }

    // --- состояние (= сейв) ---
    /// <summary>Регионы по id (цельные, из сценария).</summary>
    public Dictionary<string, Region> Regions { get; }
    /// <summary>Страны по id (нац. рынки + страновое состояние).</summary>
    public Dictionary<string, Country> Countries { get; }

    // --- параметры ---
    /// <summary>Масштаб единицы мощности (из config): множитель выпуска/занятости/входов.</summary>
    public int CapacityScale { get; }
    /// <summary>База в днях для стартового склада (из сценария).</summary>
    public int StartingStockDays { get; }
    /// <summary>Единственный источник случайности (детерминизм). Сид — из рантайма.</summary>
    public Random Rng { get; }
    /// <summary>Прожитых тиков (дней). Меняет только шаг тика через <see cref="AdvanceTick"/>.</summary>
    public int TickCount { get; private set; }

    /// <summary>Собирает мир: сохраняет контент/состояние и строит нац. рынки стран.</summary>
    /// <param name="seed">Сид RNG (рантайм/сессия): фикс в тестах, random/игрок в игре.</param>
    public World(
        Config config,
        Scenario scenario,
        Dictionary<string, Product> products,
        Dictionary<string, Building> buildings,
        Dictionary<string, Region> regions,
        Dictionary<string, Country> countries,
        int seed)
    {
        Products = products;
        Buildings = buildings;
        Regions = regions;
        Countries = countries;
        CapacityScale = config.CapacityScale;
        StartingStockDays = scenario.StartingStockDays;
        Rng = new Random(seed);
        TickCount = 0;

        BuildMarkets();
    }

    /// <summary>Увеличивает счётчик тиков (зовёт только оркестратор тика).</summary>
    public void AdvanceTick() => TickCount++;

    /// <summary>Создаёт по рынку на товар в каждой стране: цена = start_price, склад = дни × суточный выпуск (у нескладируемого 0).</summary>
    private void BuildMarkets()
    {
        foreach (var country in Countries.Values)
        {
            var daily = CalculateDailyProduction(country.Id);
            foreach (var product in Products.Values)
            {
                var stock = product.Storable ? daily.GetValueOrDefault(product.Id) * StartingStockDays : 0;
                country.Markets[product.Id] = new Market
                {
                    ProductId = product.Id,
                    Price = product.StartPrice,
                    Stock = stock,
                };
            }
        }
    }

    /// <summary>
    /// Суточный выпуск каждого товара, приходящийся на страну: по всем регионам, где она контролирует долю,
    /// берётся доля × выпуск. Один проход по постройкам. Ключ = id товара.
    /// </summary>
    public Dictionary<string, double> CalculateDailyProduction(string countryId)
    {
        var result = new Dictionary<string, double>();

        foreach (var region in Regions.Values)
        {
            var share = region.Control.GetValueOrDefault(countryId);
            if (share <= 0) continue;

            foreach (var (buildingId, capacity) in region.Buildings)
            {
                var scaled = capacity * CapacityScale * share;
                foreach (var (productId, perLine) in Buildings[buildingId].Outputs)
                    result[productId] = result.GetValueOrDefault(productId) + scaled * perLine;
            }
        }

        return result;
    }
}
