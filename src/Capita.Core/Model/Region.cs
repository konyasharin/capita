namespace Capita.Core.Model;

public sealed class Region : IHasId
{
    public string Id { get; init; } = "";
    public Dictionary<string, float> CropSuitability { get; init; } = new();
}