namespace Capita.Core.Model;

/// <summary>
/// Национальный рынок одного товара (на страну). Хранит цену и склад между тиками
/// и буферы спроса/предложения за текущий тик.
/// </summary>
public sealed class Market
{
    /// <summary>id товара этого рынка.</summary>
    public required string ProductId { get; init; }

    /// <summary>Текущая цена. Двигается в тике по соотношению спрос/предложение.</summary>
    public double Price { get; set; }

    /// <summary>Склад: запас на руках. У storable копится между тиками; у нескладируемого = 0.</summary>
    public double Stock { get; set; }

    /// <summary>Буфер за тик: сколько доступно к продаже (произведено + со склада). Обнуляется каждый тик.</summary>
    public double Supply { get; set; }

    /// <summary>Буфер за тик: суммарный спрос (входы построек + потребление населения + …). Обнуляется каждый тик.</summary>
    public double Demand { get; set; }
}
