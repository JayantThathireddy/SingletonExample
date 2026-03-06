namespace Exercise8Singleton;

public class Scoreboard
{
    private static Dictionary<string, int> _scores = new Dictionary<string, int>();
    
    //TODO: Create Singleton Instance variable
    private static Scoreboard _instance = null;
    //TODO: Define Singleton Constructor
    private Scoreboard(Dictionary<string, int> scores)
    {
        _scores = scores;
    }

    //TODO: Define Singleton GetInstance() method
    public static Scoreboard GetInstance()
    {
        if (_instance == null)
        {
            _instance = new Scoreboard(_scores);
            return  _instance;
        }
        return _instance;
    }

    public void AddScore(string player, int points)
    {
        if (_scores.ContainsKey(player))
            _scores[player] += points;
        else
            _scores[player] = points;

        Console.WriteLine($"[{DateTime.Now}] {player} scored {points} points! | Scoreboard Hash: {_instance.GetHashCode()}");
    }

    public void DisplayScores()
    {
        Console.WriteLine("\n=== Current Scores ===");
        foreach (var entry in _scores.OrderByDescending(s => s.Value))
            Console.WriteLine($"{entry.Key}: {entry.Value}");
        Console.WriteLine("=======================\n");
    }

}