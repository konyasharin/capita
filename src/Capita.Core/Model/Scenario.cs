namespace Capita.Core.Model;

public class Scenario : IHasId
{
    public string Id { get; init; } = "";
    public string StartDate { get; init; } = "";
    public int StartingStockDays { get; init; } 
    
}