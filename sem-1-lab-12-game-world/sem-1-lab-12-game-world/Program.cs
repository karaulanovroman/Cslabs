using GameReplay;
using Microsoft.VisualBasic;
using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
namespace GameReplay;
internal static class Program
{
    private static void Main()
    {
        ReplayScreen.Run(new GameSession("world.txt","interactions.txt"));
    }
}

// В демо карта и результаты двух ходов заданы прямо в массиве снимков.
// В своей реализации загрузите карту из world.txt и действия из interactions.txt.
// Передайте в ReplayScreen.Run свой сеанс, который выполняет действия и формирует снимки.
public class Player
{
    private const int MaxHealth = 30;
    public int Health { get; private set; }
    public void TakeDamage(int damage)
    {
        if (damage < 0)
        {
            throw new ArgumentException("Урон не может быть отрицательным");
        }
        Health = Math.Max(0, Health - damage);
    }
    public void Heal(int amount)
    {
        if (amount < 0)
        {
            throw new ArgumentException("Количество восполняемого здоровья не может быть отрицательным");
        }
        Health = Math.Min(MaxHealth, Health + amount);
    }
    public Player()
    {
        Health = MaxHealth;
    }
}
public abstract class GameObject
{
    public int X { get; }
    public int Y { get; }
    public abstract char MapSymbol { get; }
    public abstract string Interact(Player player);
    protected GameObject(int x, int y)
    {
        X = x;
        Y = y;
    }

}
public class Monster : GameObject
{
    public Monster(int x, int y) : base(x, y) { }
    public override char MapSymbol => 'M';
    public override string Interact(Player player)
    {
        player.TakeDamage(10);
        return $"Монстр нанёс 10 урона. Здоровье: {player.Health}";
    }
}
public class CampFire : GameObject
{
    public CampFire(int x, int y) : base(x, y) { }
    public override char MapSymbol => 'F';
    public override string Interact(Player player)
    {
        player.Heal(5);
        return $"Костер восстановил 5 здоровья. Здоровье: {player.Health}";
    }
}
public class Chest : GameObject
{
    public Chest(int x, int y) : base(x, y) { }
    private bool _isOpened = false;
    public override char MapSymbol
    {
        get
        {
            if (_isOpened)
            {
                return 'c';
            }
            return 'C';
        }
    }
    public override string Interact(Player player)
    {
        if (_isOpened)
        {
            return "Сундук уже открыт";
        }
        _isOpened = true;
        return "Сундук открыт";
    }
}
public class World
{
    public int Width { get; }
    public int Height { get; }
    public Player Player { get; }
    GameObject?[,] Objects { get; }
    char[,] Grid { get; }
    private World(int width, int height, Player player, GameObject[,] objects, char[,] grid)
    {
        Width = width;
        Height = height;
        Player = player;
        Objects = objects;
        Grid = grid;
    }
    public static World Load(string path)
    {
        string[] lines = File.ReadAllLines(path);
        string[] proportions = lines[0].Split('|');
        int width = int.Parse(proportions[0]);
        int height = int.Parse(proportions[1]);
        GameObject[,] objects = new GameObject[height, width];
        char[,] grid = new char[height, width];
        Player? player = null;
        for (int y = 0; y < height; y++)
        {
            string line = lines[y + 1];
            for (int x = 0; x < width; x++)
            {
                char symbol = line[x];
                switch (symbol)
                {
                    case 'M':
                        objects[y, x] = new Monster(x, y);
                        grid[y, x] = '.';
                        break;
                    case 'F':
                        objects[y, x] = new CampFire(x, y);
                        grid[y, x] = '.';
                        break;
                    case 'C':
                        objects[y, x] = new Chest(x, y);
                        grid[y, x] = '.';
                        break;
                    case 'P':
                        player = new Player();
                        grid[y, x] = 'P';
                        break;
                    default:
                        grid[y, x] = symbol;
                        break;
                }
            }
        }
        return new World(width, height, player, objects, grid);

    }
    public GameObject? FindAt(int x, int y)
    {
        if (x >= Width || y >= Height || x < 0 || y < 0)
        {
            return null;
        }
        return Objects[y, x];
    }
    public List<string> GetMapRows()
    {
        var rows = new List<string>(Height);
        for (int y = 0; y < Height; y++)
        {
            char[] row = new char[Width];
            for (int x = 0; x < Width; x++)
            {
                if (Objects[y, x] != null)
                    row[x] = Objects[y, x].MapSymbol;
                else
                    row[x] = Grid[y, x];
            }
            rows.Add(new string(row));
        }
        return rows;
    }

}
public static class StringBuilderExtensions
{
    public static void AppendGameEvent(this StringBuilder sb, int step, int x, int y, string result)
    {
        sb.AppendLine($"Ход {step} | ({x}, {y}) | {result}");
    }
}
sealed class DemoSession : IReplaySession
{
    private static readonly ReplayFrame[] Frames =
    {
        new ReplayFrame(new[] { "#####", "#PCM#", "#####" }, 30, 0, 2, null, ""),
        new ReplayFrame(new[] { "#####", "#PcM#", "#####" }, 30, 1, 2,
            new ReplayCell(2, 1), "Ход 1 | (2, 1) | Сундук открыт."),
        new ReplayFrame(new[] { "#####", "#PcM#", "#####" }, 20, 2, 2,
            new ReplayCell(3, 1),
            "Ход 1 | (2, 1) | Сундук открыт." + Environment.NewLine
            + "Ход 2 | (3, 1) | Монстр нанёс 10 урона. Здоровье: 20." + Environment.NewLine
            + "Итоговое здоровье: 20.")
    };



    private int _step;

    public ReplayFrame GetFrame() => Frames[_step];

    public void Step()
    {
        if (_step < Frames.Length - 1)
        {
            _step++;
        }
    }
}
public class GameSession : IReplaySession
{
    private World _world { get; }
    public List<ReplayCell> Targets { get; }
    private int _completedSteps = 0;
    private ReplayCell? _lastTarget = null;
    private StringBuilder Log { get; } = new();
    public GameSession(string worldPath, string interactionsPath)
    {
        _world = World.Load(worldPath);
        Targets = ParseInteractions(interactionsPath);
    }
    static List<ReplayCell> ParseInteractions(string interactionsPath)
    {
        List<ReplayCell> result = new();
        foreach (string line in File.ReadAllLines(interactionsPath))
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }
            string[] cellInfo = line.Split('|');
            result.Add(new ReplayCell(int.Parse(cellInfo[0]), int.Parse(cellInfo[1])));
        }
        return result;
    }
    public ReplayFrame GetFrame()
    {
        return new ReplayFrame(_world.GetMapRows(),_world.Player.Health,_completedSteps,Targets.Count,_lastTarget,Log.ToString());
    }
    public void Step()
    {
        if (_completedSteps >= Targets.Count)
        {
            return;
        }
        
        ReplayCell target = Targets[_completedSteps];
        _completedSteps++;
        _lastTarget = target;
        GameObject? currentObject = _world.FindAt(target.X, target.Y);
        string result;
        if (currentObject != null)
        {
            result = currentObject.Interact(_world.Player);
        }
        else
        {
            result = "Объект для взаимодействия отсутствует.";
        }

        Log.AppendGameEvent(_completedSteps, target.X, target.Y, result);
        if (_completedSteps == Targets.Count)
        {
            Log.AppendLine($"Итоговое здоровье {_world.Player.Health}");
            File.WriteAllText("game.log", Log.ToString());
        }
    }
}
