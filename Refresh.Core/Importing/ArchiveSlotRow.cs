namespace Refresh.Core.Importing;

public class ArchiveSlotRow
{
    public required int Id { get; init; }
    public required string NpHandle { get; init; }
    public required int LocationX { get; init; }
    public required int LocationY { get; init; }
    public required int Game { get; init; }
    public string? Name { get; init; }
    public string? Description { get; init; }
    public byte[]? RootLevel { get; init; }
    public byte[]? Icon { get; init; }
    public required bool InitiallyLocked { get; init; }
    public required bool IsSubLevel { get; init; }
    public required bool Shareable { get; init; }
    public string? LevelType { get; init; }
    public int? MinPlayers { get; init; }
    public int? MaxPlayers { get; init; }
    public required bool IsAdventurePlanet { get; init; }
    public bool? Mmpick { get; init; }
    public long? FirstPublished { get; init; }
    public long? LastUpdated { get; init; }
    public byte[]? Thumbnail { get; init; }
}
