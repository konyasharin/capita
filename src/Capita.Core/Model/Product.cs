namespace Capita.Core.Model;

/// <summary>Определение товара (data/products). Неизменяемо после загрузки.</summary>
public sealed class Product : IHasId
{
    /// <summary>Машинный id, напр. "steel". Ключ перевода: products.{id}.name.</summary>
    public string Id { get; init; } = "";

    /// <summary>Уровень в цепочке: raw | intermediate | final | service. Описательный тег, не правило потребления.</summary>
    public string Tier { get; init; } = "";

    /// <summary>Якорь стартовой цены в локальной валюте. Не фикс — в игре цена двигается от спроса/предложения.</summary>
    public double StartPrice { get; init; }

    /// <summary>Базовое предпочтение населения (относительный вес в корзине). 0 = напрямую не покупают (сырьё/капитал).</summary>
    public double HouseholdDemandWeight { get; init; }

    /// <summary>Можно ли хранить на складе. У услуг и электричества false: произвели = потребили в тот же тик.</summary>
    public bool Storable { get; init; }

    /// <summary>Сырьё из недр (нефть, руды) истощается → true. Агро и переработка возобновляемы → false.</summary>
    public bool Depletable { get; init; }
}
