namespace Capita.Core.Model;

/// <summary>
/// Страна — рантайм-сущность (грузится из scenarios/{id}/countries/{code}.json).
/// Регионами НЕ владеет напрямую — владение живёт в <see cref="Region.Control"/>.
/// Держит своё страновое состояние: нац. рынки (позже — казна, правительство, ЦБ).
/// </summary>
public sealed class Country : IHasId
{
    /// <summary>Код страны, напр. "rus".</summary>
    public string Id { get; init; } = "";

    /// <summary>Нац. рынок на товар: productId → Market. Строится в World при сборке.</summary>
    public Dictionary<string, Market> Markets { get; } = new();
}
