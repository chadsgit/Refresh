using Refresh.Core.Importing;
using Refresh.Database.Query;

namespace RefreshTests.GameServer.Tests.Importing;

public class ArchiveLevelCreateInfoTests : GameServerTest
{
    [Test]
    public void MapsFullyPopulatedSlot()
    {
        ArchiveSlotRow slot = new()
        {
            Id = 1,
            NpHandle = "OwenP",
            LocationX = 5,
            LocationY = 7,
            Game = 1,
            Name = "Test Level",
            Description = "A test level",
            RootLevel = new byte[] { 0xAA },
            Icon = new byte[] { 0xBB },
            InitiallyLocked = true,
            IsSubLevel = false,
            Shareable = true,
            LevelType = "versus",
            MinPlayers = 2,
            MaxPlayers = 3,
            IsAdventurePlanet = false,
            Mmpick = true,
            FirstPublished = 1700000000000,
            LastUpdated = 1710000000000,
            Thumbnail = new byte[] { 0xCC },
        };

        ArchiveLevelCreateInfo createInfo = ArchiveLevelCreateInfo.FromSlotRow(slot, "aabbcc", "ddeeff");

        ISerializedPublishLevel iface = createInfo;
        Assert.That(iface.Title, Is.EqualTo("Test Level"));
        Assert.That(iface.Description, Is.EqualTo("A test level"));
        Assert.That(iface.IconHash, Is.EqualTo("ddeeff"));
        Assert.That(iface.Location.X, Is.EqualTo(5));
        Assert.That(iface.Location.Y, Is.EqualTo(7));
        Assert.That(iface.FinalPublisherLabels, Is.Empty);
        Assert.That(iface.RootResource, Is.EqualTo("aabbcc"));
        Assert.That(iface.MinPlayers, Is.EqualTo(2));
        Assert.That(iface.MaxPlayers, Is.EqualTo(3));
        Assert.That(iface.EnforceMinMaxPlayers, Is.False);
        Assert.That(iface.SameScreenGame, Is.False);
        Assert.That(iface.LevelType, Is.EqualTo("versus"));
        Assert.That(iface.IsLocked, Is.True);
        Assert.That(iface.IsSubLevel, Is.False);
        Assert.That(iface.IsCopyable, Is.EqualTo(1));
        Assert.That(iface.RequiresMoveController, Is.False);
        Assert.That(iface.IsAdventure, Is.False);
        Assert.That(iface.BackgroundGuid, Is.Null);
    }

    [Test]
    public void AppliesDefaultsForSparseSlot()
    {
        ArchiveSlotRow slot = new()
        {
            Id = 2,
            NpHandle = "SparseUser",
            LocationX = 0,
            LocationY = 0,
            Game = 0,
            Name = null,
            Description = null,
            RootLevel = new byte[] { 0xAA },
            Icon = null,
            InitiallyLocked = false,
            IsSubLevel = false,
            Shareable = false,
            LevelType = null,
            MinPlayers = null,
            MaxPlayers = null,
            IsAdventurePlanet = false,
            Mmpick = null,
            FirstPublished = null,
            LastUpdated = null,
            Thumbnail = null,
        };

        ArchiveLevelCreateInfo createInfo = ArchiveLevelCreateInfo.FromSlotRow(slot, "aabbcc", "0");

        ISerializedPublishLevel iface = createInfo;
        Assert.That(iface.Title, Is.EqualTo(""));
        Assert.That(iface.Description, Is.EqualTo(""));
        Assert.That(iface.IconHash, Is.EqualTo("0"));
        Assert.That(iface.LevelType, Is.EqualTo(""));
        Assert.That(iface.MinPlayers, Is.EqualTo(1));
        Assert.That(iface.MaxPlayers, Is.EqualTo(4));
        Assert.That(iface.IsCopyable, Is.EqualTo(0));
    }
}
