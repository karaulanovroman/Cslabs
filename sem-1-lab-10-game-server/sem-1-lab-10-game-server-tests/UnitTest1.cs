using NUnit.Framework;
using sem_1_lab_10_game_server;

namespace sem_1_lab_10_game_server.Tests;

public class GameServerTests
{
    [Test]
    public void PlayerConstructor_ValidArguments_SetsProperties()
    {
        var player = new Player("NorthernFox", 18, 85, true);

        Assert.That(player.Login, Is.EqualTo("NorthernFox"));
        Assert.That(player.Level, Is.EqualTo(18));
        Assert.That(player.Health, Is.EqualTo(85));
        Assert.That(player.IsOnline, Is.True);
    }

    [TestCase("", 1, 100)]
    [TestCase("   ", 1, 100)]
    [TestCase("Fox", 0, 100)]
    [TestCase("Fox", -5, 100)]
    [TestCase("Fox", 1, -10)]
    [TestCase("Fox", 1, 150)]
    public void PlayerConstructor_InvalidArguments_ThrowsArgumentException(string login, int level, int health)
    {
        Assert.Throws<ArgumentException>(() => new Player(login, level, health, true));
    }

    [Test]
    public void PlayerParse_ValidLine_ReturnsPlayer()
    {
        var player = Player.Parse("PixelMage|12|75|true");

        Assert.That(player.Login, Is.EqualTo("PixelMage"));
        Assert.That(player.Level, Is.EqualTo(12));
        Assert.That(player.Health, Is.EqualTo(75));
        Assert.That(player.IsOnline, Is.True);
    }

    [TestCase("")]
    [TestCase("PixelMage|12")]
    public void PlayerParse_InvalidFormat_ThrowsFormatException(string line)
    {
        Assert.Throws<FormatException>(() => Player.Parse(line));
    }

    [Test]
    public void ConnectAndDisconnect_ValidTransitions_UpdatesIsOnline()
    {
        var player = new Player("StoneWolf", 9, 50, false);

        player.Connect();
        Assert.That(player.IsOnline, Is.True);

        player.Disconnect();
        Assert.That(player.IsOnline, Is.False);
    }

    [Test]
    public void Connect_AlreadyOnline_ThrowsInvalidOperationException()
    {
        var player = new Player("NorthernFox", 18, 100, true);
        Assert.Throws<InvalidOperationException>(() => player.Connect());
    }

    [Test]
    public void Disconnect_AlreadyOffline_ThrowsInvalidOperationException()
    {
        var player = new Player("OldMiner", 4, 30, false);
        Assert.Throws<InvalidOperationException>(() => player.Disconnect());
    }

    [Test]
    public void AddPlayer_DuplicateLogin_ThrowsArgumentException()
    {
        var server = new GameServer();
        server.AddPlayer(new Player("NorthernFox", 18, 100, true));

        Assert.Throws<ArgumentException>(() => server.AddPlayer(new Player("NorthernFox", 1, 50, false)));
    }

    [Test]
    public void FindPlayer_DictAndList_ReturnSamePlayer()
    {
        var server = new GameServer();
        var fox = new Player("NorthernFox", 18, 100, true);
        server.AddPlayer(fox);

        Assert.That(server.FindPlayerByDict("NorthernFox"), Is.SameAs(fox));
        Assert.That(server.FindPlayerByList("NorthernFox"), Is.SameAs(fox));
    }

    [Test]
    public void FindPlayer_UnknownLogin_ThrowsArgumentException()
    {
        var server = new GameServer();

        Assert.Throws<ArgumentException>(() => server.FindPlayerByDict("Ghost"));
        Assert.Throws<ArgumentException>(() => server.FindPlayerByList("Ghost"));
    }

    [Test]
    public void ServerConnectAndDisconnect_UpdatesPlayerStateAcrossCollections()
    {
        var server = new GameServer();
        server.AddPlayer(new Player("StoneWolf", 9, 50, false));

        server.Connect("StoneWolf");
        Assert.That(server.FindPlayerByList("StoneWolf").IsOnline, Is.True);

        server.Disconnect("StoneWolf");
        Assert.That(server.FindPlayerByDict("StoneWolf").IsOnline, Is.False);
    }

    [Test]
    public void LoadFromFile_ValidCsv_LoadsAllPlayers()
    {
        string tempFile = Path.GetTempFileName();
        try
        {
            File.WriteAllLines(tempFile, new[]
            {
                "NorthernFox|18|100|true",
                "PixelMage|12|75|true",
                ""
            });

            var server = new GameServer();
            server.LoadFromFile(tempFile);

            Assert.That(server.FindPlayerByDict("PixelMage").Level, Is.EqualTo(12));
            Assert.That(server.GetPlayersInfo().Count, Is.EqualTo(2));
        }
        finally
        {
            File.Delete(tempFile);
        }
    }
}
