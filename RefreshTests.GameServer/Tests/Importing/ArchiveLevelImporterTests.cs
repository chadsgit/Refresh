using Bunkum.Core.Storage;
using Refresh.Common.Helpers;
using Refresh.Core.Importing;
using Refresh.Database.Models.Assets;
using Refresh.Database.Models.Authentication;
using Refresh.Database.Models.Levels;
using Refresh.Database.Models.Users;

namespace RefreshTests.GameServer.Tests.Importing;

public class ArchiveLevelImporterTests : GameServerTest
{
    private static readonly byte[] TexLeafData = [0x54, 0x45, 0x58, 0x20];
    private const string TexLeafHash = "9488801db61c5313db3bb15db7d66fd26df7e789";

    private static readonly byte[] LvlRootData =
    [
        0x4C, 0x56, 0x4C, 0x62,
        0x00, 0x00, 0x01, 0x09,
        0x00, 0x00, 0x00, 0x0C,
        0x00, 0x00, 0x00, 0x01,
        0x01,
        0x94, 0x88, 0x80, 0x1D, 0xB6, 0x1C, 0x53, 0x13, 0xDB, 0x3B, 0xB1, 0x5D, 0xB7, 0xD6, 0x6F, 0xD2, 0x6D, 0xF7, 0xE7, 0x89,
        0x00, 0x00, 0x00, 0x00,
    ];
    private const string LvlRootHash = "5c4312c029ca88f0f14b68e7a6871d6cbb4158ee";

    private static readonly byte[] IconData = [0x54, 0x45, 0x58, 0x20, 0x01];
    private const string IconHash = "c0fedcba960a8234b1d9fccdde777ff762a2ca9a";

    private class TestArchiveDataStore : IDataStore
    {
        private readonly string _root;

        public TestArchiveDataStore(string root) { this._root = root; }

        public void WriteAsset(string hash, byte[] data)
        {
            string dir = Path.Combine(this._root, $"dry23r{hash[0]}", hash[..2], hash[2..4]);
            Directory.CreateDirectory(dir);
            File.WriteAllBytes(Path.Combine(dir, hash), data);
        }

        private string GetPath(string hash) => Path.Combine(this._root, $"dry23r{hash[0]}", hash[..2], hash[2..4], hash);

        public bool ExistsInStore(string key) => File.Exists(this.GetPath(key));
        public byte[] GetDataFromStore(string key) => File.ReadAllBytes(this.GetPath(key));
        public Stream GetStreamFromStore(string key) => File.OpenRead(this.GetPath(key));
        public string[] GetKeysFromStore() => [];
        public bool WriteToStore(string key, byte[] data) => throw new NotSupportedException();
        public bool WriteToStoreFromStream(string key, Stream data) => throw new NotSupportedException();
        public Stream OpenWriteStream(string key) => throw new NotSupportedException();
        public bool RemoveFromStore(string key) => throw new NotSupportedException();
    }

    private (TestContext context, TestArchiveDataStore store, string root) SetUpArchive()
    {
        TestContext context = this.GetServer(false);
        string root = Path.Combine(Path.GetTempPath(), $"archive-level-test-{Guid.NewGuid()}");
        Directory.CreateDirectory(root);
        return (context, new TestArchiveDataStore(root), root);
    }

    private static ArchiveSlotRow CreateSlot(byte[]? rootLevel, byte[]? icon = null)
    {
        return new ArchiveSlotRow
        {
            Id = 1,
            NpHandle = "OwenP",
            LocationX = 5,
            LocationY = 7,
            Game = 1,
            Name = "Test Level",
            Description = "A test level",
            RootLevel = rootLevel,
            Icon = icon,
            InitiallyLocked = false,
            IsSubLevel = false,
            Shareable = true,
            LevelType = "",
            MinPlayers = 1,
            MaxPlayers = 4,
            IsAdventurePlanet = false,
            Mmpick = true,
            FirstPublished = 1700000000000,
            LastUpdated = 1710000000000,
            Thumbnail = null,
        };
    }

    [Test]
    public void ImportsLevelWithDependencyAndIcon()
    {
        (TestContext context, TestArchiveDataStore store, string root) = this.SetUpArchive();
        try
        {
            store.WriteAsset(LvlRootHash, LvlRootData);
            store.WriteAsset(TexLeafHash, TexLeafData);
            store.WriteAsset(IconHash, IconData);

            GameUser publisher = context.CreateUser("dry-archive");
            ArchiveSlotRow slot = CreateSlot(
                rootLevel: HexHelper.HexStringToBytes(LvlRootHash),
                icon: HexHelper.HexStringToBytes(IconHash));

            (bool success, _) = ArchiveLevelImporter.ImportLevel(context.Database, store, slot, publisher);

            Assert.That(success, Is.True);

            GameLevel? level = context.Database.GetLevelByRootResource(LvlRootHash);
            Assert.That(level, Is.Not.Null);
            Assert.That(level!.Title, Is.EqualTo("Test Level"));
            Assert.That(level.IconHash, Is.EqualTo(IconHash));
            Assert.That(level.OriginalPublisher, Is.EqualTo("OwenP"));
            Assert.That(level.IsReUpload, Is.True);
            Assert.That(level.PublishDate, Is.EqualTo(DateTimeOffset.FromUnixTimeMilliseconds(1700000000000)));
            Assert.That(level.UpdateDate, Is.EqualTo(DateTimeOffset.FromUnixTimeMilliseconds(1710000000000)));
            Assert.That(level.DateTeamPicked, Is.EqualTo(level.PublishDate));

            GameAsset? rootAsset = context.Database.GetAssetFromHash(LvlRootHash);
            Assert.That(rootAsset, Is.Not.Null);
            Assert.That(rootAsset!.AssetType, Is.EqualTo(GameAssetType.Level));
            Assert.That(rootAsset.AssetFormat, Is.EqualTo(GameAssetFormat.Binary));

            Assert.That(context.Database.GetAssetFromHash(TexLeafHash), Is.Not.Null);
            Assert.That(context.Database.GetAssetFromHash(IconHash), Is.Not.Null);

            IEnumerable<string> deps = context.Database.GetAssetDependencies(rootAsset);
            Assert.That(deps, Contains.Item(TexLeafHash));
        }
        finally
        {
            Directory.Delete(root, true);
            context.Dispose();
        }
    }

    [Test]
    public void FailsWhenRootResourceFileMissing()
    {
        (TestContext context, TestArchiveDataStore store, string root) = this.SetUpArchive();
        try
        {
            GameUser publisher = context.CreateUser("dry-archive");
            ArchiveSlotRow slot = CreateSlot(rootLevel: HexHelper.HexStringToBytes(LvlRootHash));

            (bool success, string message) = ArchiveLevelImporter.ImportLevel(context.Database, store, slot, publisher);

            Assert.That(success, Is.False);
            Assert.That(message, Is.EqualTo("level data not present in archive"));
            Assert.That(context.Database.LevelExistsWithRootResource(LvlRootHash), Is.False);
        }
        finally
        {
            Directory.Delete(root, true);
            context.Dispose();
        }
    }

    [Test]
    public void FailsWhenRootLevelIsNull()
    {
        (TestContext context, TestArchiveDataStore store, string root) = this.SetUpArchive();
        try
        {
            GameUser publisher = context.CreateUser("dry-archive");
            ArchiveSlotRow slot = CreateSlot(rootLevel: null);

            (bool success, string message) = ArchiveLevelImporter.ImportLevel(context.Database, store, slot, publisher);

            Assert.That(success, Is.False);
            Assert.That(message, Is.EqualTo("no root resource for this level"));
        }
        finally
        {
            Directory.Delete(root, true);
            context.Dispose();
        }
    }

    [Test]
    public void FailsWhenAlreadyImported()
    {
        (TestContext context, TestArchiveDataStore store, string root) = this.SetUpArchive();
        try
        {
            store.WriteAsset(LvlRootHash, LvlRootData);
            GameUser publisher = context.CreateUser("dry-archive");
            context.CreateLevelWithRootResource(publisher, LvlRootHash, TokenGame.LittleBigPlanet2);

            ArchiveSlotRow slot = CreateSlot(rootLevel: HexHelper.HexStringToBytes(LvlRootHash));

            (bool success, string message) = ArchiveLevelImporter.ImportLevel(context.Database, store, slot, publisher);

            Assert.That(success, Is.False);
            Assert.That(message, Is.EqualTo("already imported"));
        }
        finally
        {
            Directory.Delete(root, true);
            context.Dispose();
        }
    }

    [Test]
    public void ImportsLevelWhenDependencyMissing()
    {
        (TestContext context, TestArchiveDataStore store, string root) = this.SetUpArchive();
        try
        {
            store.WriteAsset(LvlRootHash, LvlRootData);
            // TEX dependency (TexLeafHash) intentionally absent from archive

            GameUser publisher = context.CreateUser("dry-archive");
            ArchiveSlotRow slot = CreateSlot(rootLevel: HexHelper.HexStringToBytes(LvlRootHash));

            (bool success, _) = ArchiveLevelImporter.ImportLevel(context.Database, store, slot, publisher);

            Assert.That(success, Is.True);
            Assert.That(context.Database.LevelExistsWithRootResource(LvlRootHash), Is.True);
            Assert.That(context.Database.GetAssetFromHash(LvlRootHash), Is.Not.Null);
            Assert.That(context.Database.GetAssetFromHash(TexLeafHash), Is.Null);
        }
        finally
        {
            Directory.Delete(root, true);
            context.Dispose();
        }
    }
}
