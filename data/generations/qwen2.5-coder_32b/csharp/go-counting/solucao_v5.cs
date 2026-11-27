using System;
using System.Collections.Generic;

public enum Owner
{
    None,
    Black,
    White
}

public class GoCounting
{
    private readonly char[,] board;
    private readonly int rows;
    private readonly int cols;

    public GoCounting(string input)
    {
        var lines = input.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
        rows = lines.Length;
        cols = lines[0].Length;
        board = new char[rows, cols];

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                board[i, j] = lines[i][j];
            }
        }
    }

    public Tuple<Owner, HashSet<(int, int)>> Territory((int, int) coord)
    {
        var visited = new HashSet<(int, int)>();
        var queue = new Queue<(int, int)>();
        queue.Enqueue(coord);
        visited.Add(coord);

        Owner? owner = null;
        var territory = new HashSet<(int, int)>();

        while (queue.Count > 0)
        {
            var (x, y) = queue.Dequeue();
            territory.Add((x, y));

            foreach (var (nx, ny) in GetNeighbors(x, y))
            {
                if (visited.Contains((nx, ny))) continue;

                if (board[nx, ny] == ' ')
                {
                    queue.Enqueue((nx, ny));
                    visited.Add((nx, ny));
                }
                else if (board[nx, ny] == 'O')
                {
                    if (owner == null) owner = Owner.Black;
                    else if (owner != Owner.Black) return Tuple.Create(Owner.None, territory);
                }
                else if (board[nx, ny] == 'X')
                {
                    if (owner == null) owner = Owner.White;
                    else if (owner != Owner.White) return Tuple.Create(Owner.None, territory);
                }
            }
        }

        return Tuple.Create(owner ?? Owner.None, territory);
    }

    public Dictionary<Owner, HashSet<(int, int)>> Territories()
    {
        var territories = new Dictionary<Owner, HashSet<(int, int)>>()
        {
            { Owner.Black, new HashSet<(int, int)>() },
            { Owner.White, new HashSet<(int, int)>() }
        };
        var visited = new HashSet<(int, int)>();

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                if (board[i, j] == ' ' && !visited.Contains((i, j)))
                {
                    var result = Territory((i, j));
                    if (result.Item1 != Owner.None)
                    {
                        territories[result.Item1].UnionWith(result.Item2);
                        visited.UnionWith(result.Item2);
                    }
                }
            }
        }

        return territories;
    }

    private IEnumerable<(int, int)> GetNeighbors(int x, int y)
    {
        if (x > 0) yield return (x - 1, y);
        if (x < rows - 1) yield return (x + 1, y);
        if (y > 0) yield return (x, y - 1);
        if (y < cols - 1) yield return (x, y + 1);
    }
}