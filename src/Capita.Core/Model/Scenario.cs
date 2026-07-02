namespace Capita.Core.Model;

/// <summary>
/// Глобальные параметры сценария (scenarios/{date}/scenario.json) — состояние мира на дату.
/// НЕ содержит: выбор страны игроком, сид RNG, capacity_scale (это сессия/конфиг).
/// </summary>
public sealed class Scenario : IHasId
{
    /// <summary>Id сценария, напр. "2015".</summary>
    public string Id { get; init; } = "";

    /// <summary>Дата старта, формат "YYYY-MM-DD". Тик всегда дневной.</summary>
    public string StartDate { get; init; } = "";

    /// <summary>База в днях: стартовый склад товара = StartingStockDays × его суточный оборот (анти-голод тика 0).</summary>
    public int StartingStockDays { get; init; }
}
