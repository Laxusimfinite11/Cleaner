using System;
using System.Threading;
using System.Threading.Tasks;

namespace Clean
{
    public interface ICleaningStrategy
    {
        Task CleanAsync(Robot robot, Map map);
    }

    public class Map
    {
        private static readonly Random Random = new Random();
        private enum CellType { Dirt, Obstacle, Empty, Clean }
        private readonly CellType[,] _grid;

        public int Width { get; }
        public int Height { get; }

        public Map(int width, int height)
        {
            Width = width;
            Height = height;
            _grid = new CellType[width, height];

            Array values = Enum.GetValues(typeof(CellType));
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    _grid[x, y] = (CellType)values.GetValue(Random.Next(values.Length));
                }
            }
        }

        public bool IsInBounds(int x, int y) =>
            x >= 0 && x < Width && y >= 0 && y < Height;

        public bool IsDirt(int x, int y) =>
            IsInBounds(x, y) && _grid[x, y] == CellType.Dirt;

        public void SetDirt(int x, int y) => _grid[x, y] = CellType.Dirt;

        public bool IsClean(int x, int y) =>
            IsInBounds(x, y) && _grid[x, y] == CellType.Clean;

        public void SetClean(int x, int y) => _grid[x, y] = CellType.Clean;

        public bool IsObstacle(int x, int y) =>
            IsInBounds(x, y) && _grid[x, y] == CellType.Obstacle;

        public void SetObstacle(int x, int y) => _grid[x, y] = CellType.Obstacle;

        public bool IsEmpty(int x, int y) =>
            IsInBounds(x, y) && _grid[x, y] == CellType.Empty;

        public void SetEmpty(int x, int y) => _grid[x, y] = CellType.Empty;

        public void CleanCell(int x, int y)
        {
            if (IsInBounds(x, y))
            {
                _grid[x, y] = CellType.Clean;
            }
        }

        public bool IsFullyClean()
        {
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    if (_grid[x, y] == CellType.Dirt) return false;
                }
            }
            return true;
        }

        public void Display(int? robotX = null, int? robotY = null)
        {
            Console.Clear();
            Console.WriteLine("Vacuum Cleaner Robot");
            Console.WriteLine("=================================");
            Console.WriteLine("Legend: #=Obstacle, D=Dirt, .=Empty, R=Robot, C=Clean");

            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    if (robotX.HasValue && robotX == x && robotY.HasValue && robotY == y)
                    {
                        Console.Write("R ");
                    }
                    else
                    {
                        switch (_grid[x, y])
                        {
                            case CellType.Empty: Console.Write(". "); break;
                            case CellType.Dirt: Console.Write("D "); break;
                            case CellType.Clean: Console.Write("C "); break;
                            case CellType.Obstacle: Console.Write("# "); break;
                        }
                    }
                }
                Console.WriteLine();
            }
            Thread.Sleep(200);
        }
    }

    public class Robot
    {
        private readonly Map _map;
        private ICleaningStrategy? _strategy;
        public int X { get; private set; }
        public int Y { get; private set; }

        public Robot(Map map)
        {
            _map = map;
            X = 0;
            Y = 0;
        }

        public void SetStrategy(ICleaningStrategy strategy)
        {
            _strategy = strategy;
        }

        public bool MoveTo(int newX, int newY)
        {
            if (_map.IsInBounds(newX, newY) && !_map.IsObstacle(newX, newY))
            {
                X = newX;
                Y = newY;
                _map.Display(X, Y);
                return true;
            }
            return false;
        }

        public void CleanCurrentCell()
        {
            if (_map.IsDirt(X, Y))
            {
                _map.CleanCell(X, Y);
                _map.Display(X, Y);
            }
        }

        public async Task StartCleaningAsync()
        {
            if (_strategy == null)
            {
                Console.WriteLine("No cleaning strategy set!");
                return;
            }
            await _strategy.CleanAsync(this, _map);
        }
    }

    // ================== STRATEGIES ===================

    public class SPatternStrategy : ICleaningStrategy
    {
        public async Task CleanAsync(Robot robot, Map map)
        {
            Console.WriteLine("Starting S-Pattern Cleaning...");
            int direction = 1;

            for (int y = 0; y < map.Height; y++)
            {
                int startX = (direction == 1) ? 0 : map.Width - 1;
                int endX = (direction == 1) ? map.Width : -1;

                for (int x = startX; x != endX; x += direction)
                {
                    robot.MoveTo(x, y);
                    robot.CleanCurrentCell();
                }
                direction *= -1;
                await Task.Delay(100);
            }
        }
    }

    public class RandomPatternStrategy : ICleaningStrategy
    {
        private static readonly Random Random = new Random();

        public async Task CleanAsync(Robot robot, Map map)
        {
            Console.WriteLine("Starting Random Cleaning...");
            while (!map.IsFullyClean())
            {
                int axis = Random.Next(0, 2);  // 0 = X, 1 = Y
                int move = Random.Next(0, 2) == 0 ? -1 : 1;

                if (axis == 0)
                {
                    robot.MoveTo(robot.X + move, robot.Y);
                }
                else
                {
                    robot.MoveTo(robot.X, robot.Y + move);
                }

                robot.CleanCurrentCell();
                await Task.Delay(100);
            }
        }
    }

    // ================== MAIN ===================

    public class Program
    {
        public static async Task Main(string[] args)
        {
            Console.WriteLine("Hello, Bols.");
            Map myMap = new Map(10, 15);

            Robot tyler = new Robot(myMap);

            // Choose strategy
            Console.WriteLine("Choose Cleaning Strategy: (1) S-Pattern, (2) Random");
            string choice = Console.ReadLine();

            if (choice == "1")
                tyler.SetStrategy(new SPatternStrategy());
            else
                tyler.SetStrategy(new RandomPatternStrategy());

            await tyler.StartCleaningAsync();

            Console.WriteLine("Done.");
            Console.ReadKey();
        }
    }
}
