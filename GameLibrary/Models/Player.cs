using System.Text.Json.Serialization;

namespace GameLibrary.Models;

// These attributes store a "type" field in JSON so the correct subclass is rebuilt on load.
[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(CasualPlayer), "casual")]
[JsonDerivedType(typeof(ProPlayer), "pro")]
public abstract class Player : Person
{
    private readonly List<GameStat> _stats;

    public IReadOnlyList<GameStat> Stats => _stats;

    [JsonIgnore] public double TotalHours => _stats.Sum(s => s.HoursPlayed);
    [JsonIgnore] public int BestScore => _stats.Count == 0 ? 0 : _stats.Max(s => s.HighScore);
    [JsonIgnore] public abstract string PlayerType { get; }

    protected Player(int id, string username, IReadOnlyList<GameStat>? stats)
        : base(id, username)
    {
        _stats = stats?.ToList() ?? new List<GameStat>();
        if (_stats.Any(s => s is null))
            throw new ArgumentException("A game record is empty.");
    }

    public GameStat? FindStat(string gameName) =>
        _stats.FirstOrDefault(s => s.GameName.Equals(gameName.Trim(), StringComparison.OrdinalIgnoreCase));

    public void RecordSession(string gameName, double hours, int score)
    {
        var stat = FindStat(gameName);
        if (stat is null) _stats.Add(new GameStat(gameName, hours, score));
        else stat.AddSession(hours, score);
    }

    // Polymorphism: subclasses can extend this description.
    public virtual string Describe() =>
        $"[{Id}] {Username} ({PlayerType}) - {TotalHours:0.#} hrs, best score {BestScore}";
}