namespace Capita.Core.Model;

public class RegionState : IHasId
{
    public string Id { get; init; } = "";
    public int Population { get; set; }
    public int LaborForce { get; set; }
    public string[] Deposits { get; set; } = [];
    public Dictionary<string, int> Buildings { get; set; } = new();
}