namespace Capita.Core.Model;

/// <summary>
/// Определение региона — ВЕЧНАЯ география (data/regions), общая для всех сценариев.
/// Состояние на дату (население, постройки, владелец) лежит отдельно в <see cref="RegionState"/>.
/// </summary>
public sealed class Region : IHasId
{
    /// <summary>Нейтральный id места, напр. "moscow". Без страны: владелец меняется, идентичность — нет.</summary>
    public string Id { get; init; } = "";

    /// <summary>Пригодность под культуры: ключ = id культуры, значение 0..1 (множитель урожайности ферм). Климат ~постоянен.</summary>
    public Dictionary<string, double> CropSuitability { get; init; } = new();
}
