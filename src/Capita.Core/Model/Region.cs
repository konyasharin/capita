namespace Capita.Core.Model;

/// <summary>
/// Регион — весь одним объектом (грузится из scenarios/{id}/regions/{id}.json).
/// Своё для каждого сценария; def и state НЕ разделены (одно место, одно имя).
/// </summary>
public sealed class Region : IHasId
{
    /// <summary>id региона, напр. "moscow" (нейтральный, без страны).</summary>
    public string Id { get; init; } = "";

    /// <summary>Пригодность под культуры (ключ = id культуры, 0..1). По конвенции не мутируем (климат).</summary>
    public Dictionary<string, double> CropSuitability { get; init; } = new();

    /// <summary>Население (мутабельно — демография/тик).</summary>
    public int Population { get; set; }

    /// <summary>Рабочая сила — предложение труда (≈ 50% населения).</summary>
    public int LaborForce { get; set; }

    /// <summary>Разведанные минералы для добычи: подмножество [oil, coal, iron_ore]. Гейтит шахты.</summary>
    public List<string> Deposits { get; set; } = [];

    /// <summary>Мощности: ключ = id постройки, значение = число единиц (×CapacityScale линий).</summary>
    public Dictionary<string, int> Buildings { get; set; } = new();

    /// <summary>Контроль: countryId → доля региона 0..1 (Σ = 1). Владение; позже станет производным от точек карты.</summary>
    public Dictionary<string, double> Control { get; set; } = new();
}
