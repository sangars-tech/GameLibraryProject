using GameLibrary.Algorithms;
using GameLibrary.Data;
using GameLibrary.Exceptions;
using GameLibrary.Interfaces;
using GameLibrary.Models;
using GameLibrary.Patterns;
using GameLibrary.Services;
using Xunit;

namespace GameLibrary.Tests;

public class PlayerTests
{
    // Fakes keep tests away from real files.
    private class FakeRepository : IPlayerRepository
    {
        public List<Player> Load() => new();
        public void Save(IEnumerable<Player> players) { }
    }

    private class FakeLogger : ILogger
    {
        public void Log(string message) { }
    }

    private static PlayerManager NewManager() => new(new FakeRepository(), new FakeLogger());

    [Fact]
    public void RecordSession_AddsHoursAndKeepsBestScore()
    {
        var player = new CasualPlayer(1, "sam");
        player.RecordSession("Chess", 2, 500);
        player.RecordSession("chess", 3, 100);

        Assert.Equal(5, player.TotalHours);
        Assert.Equal(500, player.BestScore);
    }

    [Fact]
    public void AddPlayer_DuplicateId_Throws()
    {
        var manager = NewManager();
        manager.AddPlayer(PlayerKind.Casual, 1, "sam");

        Assert.Throws<DuplicatePlayerException>(() => manager.AddPlayer(PlayerKind.Pro, 1, "alex"));
    }

    [Fact]
    public void Factory_Pro_CreatesProPlayer()
    {
        var player = PlayerFactory.Create(PlayerKind.Pro, 1, "sam", "Reds");

        var pro = Assert.IsType<ProPlayer>(player);
        Assert.Equal("Reds", pro.TeamName);
    }

    [Fact]
    public void BinarySearch_FindsExistingAndReturnsNullForMissing()
    {
        var players = new List<Player>
        {
            new CasualPlayer(2, "a"), new CasualPlayer(5, "b"), new CasualPlayer(9, "c")
        };

        Assert.Equal("c", PlayerSearch.BinarySearchById(players, 9)?.Username);
        Assert.Null(PlayerSearch.BinarySearchById(players, 4));
    }

    [Fact]
    public void BubbleSort_MatchesBuiltInSort()
    {
        var numbers = new[] { 5, 1, 4, 1, 3 };

        var manual = new BubbleSortStrategy<int>().Sort(numbers, (a, b) => a.CompareTo(b));
        var builtIn = new BuiltInSortStrategy<int>().Sort(numbers, (a, b) => a.CompareTo(b));

        Assert.Equal(builtIn, manual);
    }

    [Fact]
    public void Repository_SaveThenLoad_KeepsPlayerType()
    {
        string path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.json");
        try
        {
            var repository = new JsonPlayerRepository(path);
            var player = new ProPlayer(1, "sam", "Reds");
            player.RecordSession("Chess", 2, 50);
            repository.Save(new Player[] { player });

            var loaded = Assert.IsType<ProPlayer>(Assert.Single(repository.Load()));
            Assert.Equal(50, loaded.BestScore);
        }
        finally { File.Delete(path); }
    }

    [Fact]
    public void Repository_MalformedFile_ThrowsAndCanContinue()
    {
        string folder = Directory.CreateTempSubdirectory().FullName;
        try
        {
            string path = Path.Combine(folder, "players.json");
            File.WriteAllText(path, "{ not json");

            var error = Assert.Throws<DataStoreException>(() => new JsonPlayerRepository(path).Load());
            Assert.True(error.CanContinue);
            Assert.Single(Directory.GetFiles(folder, "*.bak"));
        }
        finally { Directory.Delete(folder, true); }
    }

    [Fact]
    public void GameStat_NegativeHours_Throws()
    {
        Assert.Throws<ArgumentException>(() => new GameStat("Chess", -1, 100));
    }

    [Fact]
    public void MostActive_PutsPlayerWithMostHoursFirst()
    {
        var sam = new CasualPlayer(1, "sam");
        sam.RecordSession("Chess", 3, 500);
        var ram = new ProPlayer(2, "ram", "Reds");
        ram.RecordSession("Chess", 5, 300);
        var reports = new ReportService(new BubbleSortStrategy<Player>());

        var result = reports.MostActive(new Player[] { sam, ram });

        Assert.Equal("ram", result[0].Username);
    }
}