using Microsoft.Data.Sqlite;

namespace Refresh.Core.Importing;

public class ArchiveDryDatabase
{
    public ArchiveSlotRow? GetSlotById(string databasePath, int id)
    {
        using SqliteConnection connection = new($"Data Source={databasePath};Mode=ReadOnly");
        connection.Open();

        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = """
            SELECT id, npHandle, locationX, locationY, game, name, description, rootLevel, icon,
                   initiallyLocked, isSubLevel, shareable, leveltype, minPlayers, maxPlayers,
                   isAdventurePlanet, mmpick, firstPublished, lastUpdated, thumbnail
            FROM slot
            WHERE id = @id
            """;
        command.Parameters.AddWithValue("@id", id);

        using SqliteDataReader reader = command.ExecuteReader();
        if (!reader.Read())
            return null;

        return new ArchiveSlotRow
        {
            Id = reader.GetInt32(0),
            NpHandle = reader.GetString(1),
            LocationX = reader.GetInt32(2),
            LocationY = reader.GetInt32(3),
            Game = reader.GetInt32(4),
            Name = reader.IsDBNull(5) ? null : reader.GetString(5),
            Description = reader.IsDBNull(6) ? null : reader.GetString(6),
            RootLevel = reader.IsDBNull(7) ? null : (byte[])reader[7],
            Icon = reader.IsDBNull(8) ? null : (byte[])reader[8],
            InitiallyLocked = reader.GetInt32(9) != 0,
            IsSubLevel = reader.GetInt32(10) != 0,
            Shareable = reader.GetInt32(11) != 0,
            LevelType = reader.IsDBNull(12) ? null : reader.GetString(12),
            MinPlayers = reader.IsDBNull(13) ? null : reader.GetInt32(13),
            MaxPlayers = reader.IsDBNull(14) ? null : reader.GetInt32(14),
            IsAdventurePlanet = reader.GetInt32(15) != 0,
            Mmpick = reader.IsDBNull(16) ? null : reader.GetInt32(16) != 0,
            FirstPublished = reader.IsDBNull(17) ? null : reader.GetInt64(17),
            LastUpdated = reader.IsDBNull(18) ? null : reader.GetInt64(18),
            Thumbnail = reader.IsDBNull(19) ? null : (byte[])reader[19],
        };
    }
}
