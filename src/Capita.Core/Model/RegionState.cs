namespace Capita.Core.Model;

/// <summary>
/// Состояние региона на дату сценария (scenarios/{date}/countries/{code}/regions).
/// Изменяемо: тик и события будут менять население, постройки и т.д.
/// </summary>
public class RegionState : IHasId
{
    /// <summary>id региона — совпадает с id его <see cref="Region"/>-определения (по нему идёт склейка в World).</summary>
    public string Id { get; init; } = "";

    /// <summary>Население на старте сценария.</summary>
    public int Population { get; set; }

    /// <summary>Рабочая сила (готовые работать) — предложение на рынке труда. ≈ 50% населения (грубо).</summary>
    public int LaborForce { get; set; }

    /// <summary>Разведанные минералы для добычи: подмножество [oil, coal, iron_ore]. Гейтит шахты/скважины.</summary>
    public string[] Deposits { get; set; } = [];

    /// <summary>Стартовые мощности: ключ = id постройки, значение = число единиц мощности (×CapacityScale линий).</summary>
    public Dictionary<string, int> Buildings { get; set; } = new();
}
