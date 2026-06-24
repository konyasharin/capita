namespace Capita.Core.Model;

public sealed class Product : IHasId
{
    public string Id { get; init; } = "";
    public string Tier { get; init; } = "";
    public float StartPrice { get; init; }
    public float HouseholdDemandWeight { get; init; }
    public bool Storable { get; init; }
    public bool Depletable { get; init; }
}