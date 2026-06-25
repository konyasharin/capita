namespace Capita.Core.Model;

public sealed class Country : IHasId
{
    public string Id { get; init; } = "";
    public Dictionary<string, RegionState> Regions { get; init; } = [];
}