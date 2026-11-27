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
        var (x, y) = coord;
        if (x < 0 || x >= rows || y < 0 || y >= cols || board[x, y] != ' ')
        {
            return Tuple.Create(Owner.None, new HashSet<(int, int)>());
        }

        var visited = new HashSet<(int, int)>();
        var territory = new HashSet<(int, int)>();
        var queue = new Queue<(int, int)>();
        queue.Enqueue(coord);
        visited.Add(coord);

        Owner? owner = null;

        while (queue.Count > 0)
        {
            var (cx, cy) = queue.Dequeue();
            territory.Add((cx, cy));

            foreach (var (nx, ny) in GetNeighbors(cx, cy))
            {
                if (nx < 0 || nx >= rows || ny < 0 || ny >= cols)
                {
                    continue;
                }

                if (board[nx, ny] == ' ')
                {
                    if (!visited.Contains((nx, ny)))
                    {
                        visited.Add((nx, ny));
                        queue.Enqueue((nx, ny));
                    }
                }
                else
                {
                    var stoneOwner = board[nx, ny] == 'O' ? Owner.Black : Owner.White;
                    if (owner == null)
                    {
                        owner = stoneOwner;
                    }
                    else if (owner != stoneOwner)
                    {
                        return Tuple.Create(Owner.None, new HashSet<(int, int)>());
                    }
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
        yield return (x - 1, y);
        yield return (x + 1, y);
        yield return (x, y - 1);
        yield return (x, y + 1);
    }
}