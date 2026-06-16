using Bunkum.Core.Storage;
using Refresh.Common.Helpers;
using Refresh.Database;
using Refresh.Database.Models.Assets;
using Refresh.Database.Models.Authentication;
using Refresh.Database.Models.Levels;
using Refresh.Database.Models.Users;

namespace Refresh.Core.Importing;

public static class ArchiveLevelImporter
{
    public static (bool Success, string Message) ImportLevel(GameDatabaseContext database, IDataStore dataStore, ArchiveSlotRow slot, GameUser publisher)
    {
        if (slot.RootLevel == null)
            return (false, "no root resource for this level");

        string rootResourceHash = HexHelper.BytesToHexString(slot.RootLevel);

        if (!dataStore.ExistsInStore(rootResourceHash))
            return (false, "level data not present in archive");

        if (database.LevelExistsWithRootResource(rootResourceHash))
            return (false, "already imported");

        AssetImporter assetImporter = new();
        List<GameAsset> assetsToAdd = [];
        HashSet<string> visited = [];
        Queue<string> toVisit = new();
        toVisit.Enqueue(rootResourceHash);

        string? iconHash = slot.Icon == null ? null : HexHelper.BytesToHexString(slot.Icon);
        if (iconHash != null) toVisit.Enqueue(iconHash);

        string? thumbnailHash = slot.Thumbnail == null ? null : HexHelper.BytesToHexString(slot.Thumbnail);
        if (thumbnailHash != null) toVisit.Enqueue(thumbnailHash);

        while (toVisit.Count > 0)
        {
            string hash = toVisit.Dequeue();
            if (!visited.Add(hash)) continue;

            if (!dataStore.ExistsInStore(hash))
            {
                if (hash == rootResourceHash)
                    return (false, "level data not present in archive");
                continue;
            }

            byte[] data = dataStore.GetDataFromStore(hash);
            GameAsset? asset = assetImporter.ReadAndVerifyAsset(hash, data, null, database);

            if (asset == null)
            {
                if (hash == rootResourceHash)
                    return (false, "level data is corrupt");
                continue;
            }

            if (database.GetAssetFromHash(hash) == null)
                assetsToAdd.Add(asset);

            if (asset.AssetFormat.HasDependencyTree())
            {
                foreach (string dependency in assetImporter.ParseAssetDependencies(data))
                    toVisit.Enqueue(dependency);
            }
        }

        if (assetsToAdd.Count > 0)
            database.AddAssetsToDatabase(assetsToAdd);

        ArchiveLevelCreateInfo createInfo = ArchiveLevelCreateInfo.FromSlotRow(slot, rootResourceHash, iconHash ?? "0");
        GameLevel level = database.AddLevel(createInfo, (TokenGame)slot.Game, publisher);

        level.OriginalPublisher = slot.NpHandle;
        level.IsReUpload = true;
        if (slot.FirstPublished != null)
            level.PublishDate = DateTimeOffset.FromUnixTimeMilliseconds(slot.FirstPublished.Value);
        if (slot.LastUpdated != null)
            level.UpdateDate = DateTimeOffset.FromUnixTimeMilliseconds(slot.LastUpdated.Value);
        level.DateTeamPicked = slot.Mmpick == true ? level.PublishDate : null;

        database.SaveChanges();

        return (true, $"Imported level '{level.Title}' (id {level.LevelId})");
    }
}
