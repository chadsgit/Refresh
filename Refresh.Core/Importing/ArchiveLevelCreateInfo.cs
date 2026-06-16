using Refresh.Database.Models;
using Refresh.Database.Models.Levels;
using Refresh.Database.Query;

namespace Refresh.Core.Importing;

public class ArchiveLevelCreateInfo : ISerializedPublishLevel
{
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public string IconHash { get; set; } = "0";
    public GameLocation Location { get; set; } = GameLocation.Zero;
    public IEnumerable<Label> FinalPublisherLabels { get; set; } = [];
    public required string RootResource { get; set; }
    public int MinPlayers { get; set; } = 1;
    public int MaxPlayers { get; set; } = 4;
    public bool EnforceMinMaxPlayers { get; set; }
    public bool SameScreenGame { get; set; }
    public string LevelType { get; set; } = "";
    public bool IsLocked { get; set; }
    public bool IsSubLevel { get; set; }
    public int IsCopyable { get; set; }
    public bool RequiresMoveController { get; set; }
    public bool IsAdventure { get; set; }
    public string? BackgroundGuid { get; set; }

    public static ArchiveLevelCreateInfo FromSlotRow(ArchiveSlotRow slot, string rootResourceHash, string iconHash)
    {
        return new ArchiveLevelCreateInfo
        {
            Title = slot.Name ?? "",
            Description = slot.Description ?? "",
            IconHash = iconHash,
            Location = new GameLocation(slot.LocationX, slot.LocationY),
            FinalPublisherLabels = [],
            RootResource = rootResourceHash,
            MinPlayers = slot.MinPlayers ?? 1,
            MaxPlayers = slot.MaxPlayers ?? 4,
            EnforceMinMaxPlayers = false,
            SameScreenGame = false,
            LevelType = slot.LevelType ?? "",
            IsLocked = slot.InitiallyLocked,
            IsSubLevel = slot.IsSubLevel,
            IsCopyable = slot.Shareable ? 1 : 0,
            RequiresMoveController = false,
            IsAdventure = slot.IsAdventurePlanet,
            BackgroundGuid = null,
        };
    }
}
