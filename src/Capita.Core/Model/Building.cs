namespace Capita.Core.Model;

public sealed class Building : IHasId
{
    public string Id { get; init; } = "";
    public Dictionary<string, float> Inputs { get; init; } = new();
    public Dictionary<string, float> Outputs { get; init; } = new();
    public float WorkersPerUnit { get; init; }
}