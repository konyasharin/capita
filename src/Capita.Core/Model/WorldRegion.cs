namespace Capita.Core.Model;

/// <summary>
/// Рантайм-регион: склейка вечного определения (<see cref="Def"/>) и состояния сценария
/// (<see cref="State"/>) + текущий владелец. Решает «def и state лежат отдельно»: в памяти регион — один объект.
/// </summary>
public sealed class WorldRegion : IHasId
{
    /// <summary>Вечная география (id, crop_suitability). Только читается.</summary>
    public required Region Def { get; init; }

    /// <summary>Изменяемое состояние (население, постройки, deposits) — его меняет тик.</summary>
    public required RegionState State { get; init; }

    /// <summary>id страны-контролёра. Меняется при захвате/передаче региона.</summary>
    public required string CountryId { get; set; }

    /// <summary>id региона (из <see cref="Def"/>) — для IHasId и словарей.</summary>
    public string Id => Def.Id;
}
