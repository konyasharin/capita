namespace Capita.Core.Model;

public sealed class WorldRegion
{
    public required Region Def { get; init; }
    public required RegionState State { get; init; }
    public required string CountryId { get; set; }
    public string Id => Def.Id;
}