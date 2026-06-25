namespace Capita.Core.Model;

/// <summary>
/// Страна в сценарии (countries/{code}/country.json + regions/). Форма ЗАГРУЗКИ состояния:
/// контролёр + его регионы. В рантайме владение переносится на <see cref="WorldRegion.CountryId"/>.
/// </summary>
public sealed class Country : IHasId
{
    /// <summary>Код страны (= имя папки), напр. "rus". Де-факто контролёр своих регионов.</summary>
    public string Id { get; init; } = "";

    /// <summary>Состояния регионов, которыми страна владеет на старте: ключ = id региона.</summary>
    public Dictionary<string, RegionState> Regions { get; init; } = [];
}
