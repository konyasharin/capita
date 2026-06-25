namespace Capita.Core.Model;

/// <summary>
/// Определение постройки (data/buildings). Описывает ОДНУ базовую производственную линию за тик.
/// В регионе мощность хранится в крупных единицах: 1 единица = CapacityScale линий. Неизменяемо.
/// </summary>
public sealed class Building : IHasId
{
    /// <summary>Машинный id, напр. "steel_mill".</summary>
    public string Id { get; init; } = "";

    /// <summary>Потребление за тик на 1 линию: ключ = id товара, значение = сколько. Пусто у добычи сырья.</summary>
    public Dictionary<string, double> Inputs { get; init; } = new();

    /// <summary>Производство за тик на 1 линию: ключ = id товара, значение = сколько.</summary>
    public Dictionary<string, double> Outputs { get; init; } = new();

    /// <summary>Рабочих на 1 линию. Занятость = capacity × CapacityScale × WorkersPerUnit × utilization.</summary>
    public double WorkersPerUnit { get; init; }
}
