using Core.Drawing;
using Core.Drawing.DrawOption;
using Core.Engine;
using SFML.Graphics;

namespace GameOfLife;

public class GameOfLife : UserWindow
{
    private readonly int[,] _grid;
    private readonly int[,] _nextGrid;
    private const int Resolution = 40;

    private float _updateTimer;
    private const float UpdateTime = 0.125f;
    
    public GameOfLife() : base(1600, 1360, "GameOfLife")
    {
        var columns = (int)(Width / Resolution);
        var rows = (int)(Height / Resolution);
        _grid = new int[columns, rows];
        _nextGrid = new int[columns, rows];
        var random = new Random();

        IterateGrid(_grid, (i, j) =>
        {
            _grid[i, j] = random.Next(2);
            _nextGrid[i, j] = _grid[i, j];
        });
    }

    protected override void Update()
    {
        GameContext.CurrentWindow.Clear(Color.Black);

        IterateGrid(_grid, (i, j) =>
        {
            var x = i * Resolution;
            var y = j * Resolution;

            Draw.Rectangle(x, y, Resolution, Resolution, new DrawOptions
            {
                FillColor = _grid[i, j] == 1 ? Color.White : Color.Black,
                OutlineColor = _grid[i, j] == 1 ? Color.Black : Color.White,
                OutlineThickness = 2
            });
        });

        if (_updateTimer <= 0.0f)
        {
            UpdateGrid();
            _updateTimer = UpdateTime;
        }
        else
            _updateTimer -= GameContext.DeltaTime;
    }

    private int[] GetNeighbours(int[,] grid, int x, int y)
    {
        var neighbours = new int[8];
        var index = 0;
        for (var i = -1; i <= 1; i++)
        for (var j = -1; j <= 1; j++)
        {
            if (i == 0 && j == 0) continue;

            var xoff = i + x;
            var yoff = j + y;
            
            if(xoff < 0 || yoff < 0 || xoff >= grid.GetLength(0) || yoff >= grid.GetLength(1))  continue;
            neighbours[index] = grid[i + x, j + y];
            index++;
        }

        return neighbours;
    }

    private void UpdateGrid()
    {
        IterateGrid(_grid, (i, j) =>
        {
            var neighbours = GetNeighbours(_grid, i, j);
            var aliveNeighbours = neighbours.Count(n => n == 1);

            _nextGrid[i, j] = _grid[i, j] switch
            {
                1 when aliveNeighbours < 2 => 0,
                1 when aliveNeighbours is >= 2 and <= 3 => 1,
                1 when aliveNeighbours > 3 => 0,
                0 when aliveNeighbours == 3 => 1,
                _ => _grid[i, j]
            };
        });

        IterateGrid(_grid, (x, y) => { _grid[x, y] = _nextGrid[x, y]; });
    }

    private void IterateGrid(int[,] grid, Action<int, int> action)
    {
        for (var i = 0; i < grid.GetLength(0); i++)
        for (var j = 0; j < grid.GetLength(1); j++)
            action(i, j);
    }
}