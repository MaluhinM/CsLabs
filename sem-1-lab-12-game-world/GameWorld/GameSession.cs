using GameReplay;
using GameWorld.Extensions;
using System.Text;

namespace GameWorld;

public class GameSession(World world, IEnumerable<(int X, int Y)> scenario) : IReplaySession
{
    private readonly World _world = world;
    private readonly List<(int X, int Y)> _scenario = scenario.ToList();
    private readonly StringBuilder _log = new();

    private int _completedSteps;

    public int TotalSteps => _scenario.Count;

    public ReplayFrame GetFrame()
    {
        string[] mapRows = new string[_world.Height];
        for (int y = 0; y < _world.Height; y++)
        {
            char[] row = new char[_world.Width];
            for (int x = 0; x < _world.Width; x++)
            {
                GameObject? obj = _world.FindAt(x, y);
                if (x == _world.PlayerX && y == _world.PlayerY)
                {
                    row[x] = 'P';
                }
                else if (obj != null)
                {
                    row[x] = obj.MapSymbol;
                }
                else
                {
                    row[x] = _world.GetTerrainAt(x, y);
                }
            }
            mapRows[y] = new string(row);
        }

        ReplayCell? lastTarget = null;
        if (_completedSteps > 0)
        {
            var target = _scenario[_completedSteps - 1];
            lastTarget = new ReplayCell(target.X, target.Y);
        }

        return new ReplayFrame(
            mapRows,
            _world.Player.Health,
            _completedSteps,
            TotalSteps,
            lastTarget,
            _log.ToString()
        );
    }

    public void Step()
    {
        if (_completedSteps >= _scenario.Count)
            return;

        var (x, y) = _scenario[_completedSteps];
        _completedSteps++;

        GameObject? obj = _world.FindAt(x, y);
        string result;

        if (obj != null)
        {
            result = obj.Interact(_world.Player);
        }
        else
        {
            result = "Объект для взаимодействия отсутствует.";
        }

        _log.AppendGameEvent(_completedSteps, x, y, result);

        if (_completedSteps == TotalSteps)
        {
            _log.AppendLine($"Итоговое здоровье игрока: {_world.Player.Health}");
            File.WriteAllText("game.log", _log.ToString());
        }
    }
}