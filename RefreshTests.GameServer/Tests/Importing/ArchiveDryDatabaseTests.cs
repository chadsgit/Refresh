using Microsoft.Data.Sqlite;
using Refresh.Core.Importing;

namespace RefreshTests.GameServer.Tests.Importing;

public class ArchiveDryDatabaseTests : GameServerTest
{
    private static string CreateTestDatabase()
    {
        string path = Path.Combine(Path.GetTempPath(), $"archive-dry-test-{Guid.NewGuid()}.db");

        using SqliteConnection connection = new($"Data Source={path}");
        connection.Open();

        using SqliteCommand create = connection.CreateCommand();
        create.CommandText = """
            CREATE TABLE slot (
                id INTEGER NOT NULL,
                npHandle TEXT NOT NULL,
                locationX INTEGER NOT NULL,
                locationY INTEGER NOT NULL,
                game INTEGER NOT NULL,
                name TEXT,
                description TEXT,
                rootLevel BLOB,
                icon BLOB,
                initiallyLocked INTEGER NOT NULL,
                isSubLevel INTEGER NOT NULL,
                shareable INTEGER NOT NULL,
                leveltype TEXT,
                minPlayers INTEGER,
                maxPlayers INTEGER,
                isAdventurePlanet INTEGER NOT NULL,
                mmpick INTEGER,
                firstPublished INTEGER,
                lastUpdated INTEGER,
                thumbnail BLOB
            )
            """;
        create.ExecuteNonQuery();

        using SqliteCommand insertFull = connection.CreateCommand();
        insertFull.CommandText = """
            INSERT INTO slot (id, npHandle, locationX, locationY, game, name, description, rootLevel, icon,
                               initiallyLocked, isSubLevel, shareable, leveltype, minPlayers, maxPlayers,
                               isAdventurePlanet, mmpick, firstPublished, lastUpdated, thumbnail)
            VALUES (1, 'OwenP', 5, 7, 1, 'Test Level', 'A test level', x'AABBCC', x'DDEEFF',
                    1, 0, 1, 'versus', 2, 3, 0, 1, 1700000000000, 1710000000000, x'112233')
            """;
        insertFull.ExecuteNonQuery();

        using SqliteCommand insertSparse = connection.CreateCommand();
        insertSparse.CommandText = """
            INSERT INTO slot (id, npHandle, locationX, locationY, game, name, description, rootLevel, icon,
                               initiallyLocked, isSubLevel, shareable, leveltype, minPlayers, maxPlayers,
                               isAdventurePlanet, mmpick, firstPublished, lastUpdated, thumbnail)
            VALUES (2, 'SparseUser', 0, 0, 0, NULL, NULL, NULL, NULL,
                    0, 0, 0, NULL, NULL, NULL, 0, NULL, NULL, NULL, NULL)
            """;
        insertSparse.ExecuteNonQuery();

        return path;
    }

    [Test]
    public void ReturnsNullForMissingSlot()
    {
        string path = CreateTestDatabase();
        try
        {
            ArchiveDryDatabase database = new();
            ArchiveSlotRow? row = database.GetSlotById(path, 999);
            Assert.That(row, Is.Null);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Test]
    public void ReturnsFullyPopulatedSlot()
    {
        string path = CreateTestDatabase();
        try
        {
            ArchiveDryDatabase database = new();
            ArchiveSlotRow? row = database.GetSlotById(path, 1);

            Assert.That(row, Is.Not.Null);
            Assert.That(row!.Id, Is.EqualTo(1));
            Assert.That(row.NpHandle, Is.EqualTo("OwenP"));
            Assert.That(row.LocationX, Is.EqualTo(5));
            Assert.That(row.LocationY, Is.EqualTo(7));
            Assert.That(row.Game, Is.EqualTo(1));
            Assert.That(row.Name, Is.EqualTo("Test Level"));
            Assert.That(row.Description, Is.EqualTo("A test level"));
            Assert.That(row.RootLevel, Is.EqualTo(new byte[] { 0xAA, 0xBB, 0xCC }));
            Assert.That(row.Icon, Is.EqualTo(new byte[] { 0xDD, 0xEE, 0xFF }));
            Assert.That(row.InitiallyLocked, Is.True);
            Assert.That(row.IsSubLevel, Is.False);
            Assert.That(row.Shareable, Is.True);
            Assert.That(row.LevelType, Is.EqualTo("versus"));
            Assert.That(row.MinPlayers, Is.EqualTo(2));
            Assert.That(row.MaxPlayers, Is.EqualTo(3));
            Assert.That(row.IsAdventurePlanet, Is.False);
            Assert.That(row.Mmpick, Is.True);
            Assert.That(row.FirstPublished, Is.EqualTo(1700000000000));
            Assert.That(row.LastUpdated, Is.EqualTo(1710000000000));
            Assert.That(row.Thumbnail, Is.EqualTo(new byte[] { 0x11, 0x22, 0x33 }));
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Test]
    public void ReturnsSparseSlotWithNulls()
    {
        string path = CreateTestDatabase();
        try
        {
            ArchiveDryDatabase database = new();
            ArchiveSlotRow? row = database.GetSlotById(path, 2);

            Assert.That(row, Is.Not.Null);
            Assert.That(row!.Id, Is.EqualTo(2));
            Assert.That(row.NpHandle, Is.EqualTo("SparseUser"));
            Assert.That(row.Name, Is.Null);
            Assert.That(row.Description, Is.Null);
            Assert.That(row.RootLevel, Is.Null);
            Assert.That(row.Icon, Is.Null);
            Assert.That(row.LevelType, Is.Null);
            Assert.That(row.MinPlayers, Is.Null);
            Assert.That(row.MaxPlayers, Is.Null);
            Assert.That(row.Mmpick, Is.Null);
            Assert.That(row.FirstPublished, Is.Null);
            Assert.That(row.LastUpdated, Is.Null);
            Assert.That(row.Thumbnail, Is.Null);
        }
        finally
        {
            File.Delete(path);
        }
    }
}
