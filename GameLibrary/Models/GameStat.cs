namespace GameLibrary.Models;

// One player's record for one game.
public class GameStat
{
    public string GameName { get; }
    public double HoursPlayed { get; private set; }
    public int HighScore { get; private set; }

    public GameStat(string gameName, double hoursPlayed, int highScore)
    {
        if (string.IsNullOrWhiteSpace(gameName))
            throw new ArgumentException("Game name is required.");
        GameName = gameName.Trim();
        Set(hoursPlayed, highScore);
    }

    // Encapsulation: values can only change through these methods, so they are always validated.
    public void Set(double hours, int score)
    {
        if (!double.IsFinite(hours) || hours < 0)
            throw new ArgumentException("Hours must be 0 or more.");
        if (score < 0)
            throw new ArgumentException("Score must be 0 or more.");
        HoursPlayed = hours;
        HighScore = score;
    }

    // A new session adds hours, but the score changes only if it beats the old best.
    public void AddSession(double hours, int score)
    {
        if (!double.IsFinite(hours) || hours < 0)
            throw new ArgumentException("Hours must be 0 or more.");
        Set(HoursPlayed + hours, Math.Max(HighScore, score));
    }
}