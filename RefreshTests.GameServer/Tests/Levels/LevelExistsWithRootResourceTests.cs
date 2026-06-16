using Refresh.Database.Models.Authentication;
using Refresh.Database.Models.Levels;
using Refresh.Database.Models.Users;

namespace RefreshTests.GameServer.Tests.Levels;

public class LevelExistsWithRootResourceTests : GameServerTest
{
    [Test]
    public void ReturnsFalseWhenNoLevelHasRootResource()
    {
        using TestContext context = this.GetServer(false);

        bool exists = context.Database.LevelExistsWithRootResource("5c4312c029ca88f0f14b68e7a6871d6cbb4158ee");

        Assert.That(exists, Is.False);
    }

    [Test]
    public void ReturnsTrueWhenLevelHasRootResource()
    {
        using TestContext context = this.GetServer(false);
        GameUser user = context.CreateUser();
        context.CreateLevelWithRootResource(user, "5c4312c029ca88f0f14b68e7a6871d6cbb4158ee", TokenGame.LittleBigPlanet2);

        bool exists = context.Database.LevelExistsWithRootResource("5c4312c029ca88f0f14b68e7a6871d6cbb4158ee");

        Assert.That(exists, Is.True);
    }

    [Test]
    public void GetLevelByRootResourceReturnsNullWhenMissing()
    {
        using TestContext context = this.GetServer(false);

        GameLevel? level = context.Database.GetLevelByRootResource("5c4312c029ca88f0f14b68e7a6871d6cbb4158ee");

        Assert.That(level, Is.Null);
    }

    [Test]
    public void GetLevelByRootResourceReturnsMatchingLevel()
    {
        using TestContext context = this.GetServer(false);
        GameUser user = context.CreateUser();
        GameLevel created = context.CreateLevelWithRootResource(user, "5c4312c029ca88f0f14b68e7a6871d6cbb4158ee", TokenGame.LittleBigPlanet2);

        GameLevel? level = context.Database.GetLevelByRootResource("5c4312c029ca88f0f14b68e7a6871d6cbb4158ee");

        Assert.That(level, Is.Not.Null);
        Assert.That(level!.LevelId, Is.EqualTo(created.LevelId));
    }
}
