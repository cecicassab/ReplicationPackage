using System;
using System.Collections.Generic;
using System.Linq;

public enum Owner
{
    None,
    Black,
    White
}

public class GoCounting
{
    private readonly Owner[,] board;
    private readonly int rows;
    private readonly int cols;

    public GoCounting(string input)
    {
        var lines = input.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
        rows = lines.Length;
        cols = lines[0].Length;
        board = new Owner[rows, cols];

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                board[i, j] = lines[i][j] switch
                {
                    'B' => Owner.Black,
                    'W' => Owner.White,
                    _ => Owner.None
                };
            }
        }
    }

    public Tuple<Owner, HashSet<(int, int)>> Territory((int, int) coord)
    {
        var (x, y) = coord;
        if (x < 0 || x >= rows || y < 0 || y >= cols || board[x, y] != Owner.None)
        {
            return Tuple.Create(Owner.None, new HashSet<(int, int)>());
        }

        var territory = new HashSet<(int, int)>();
        var queue = new Queue<(int, int)>();
        queue.Enqueue(coord);
        territory.Add(coord);

        while (queue.Count > 0)
        {
            var (cx, cy) = queue.Dequeue();
            var neighbors = new List<(int, int)>
            {
                (cx - 1, cy),
                (cx + 1, cy),
                (cx, cy - 1),
                (cx, cy + 1)
            };

            foreach (var (nx, ny) in neighbors)
            {
                if (nx >= 0 && nx < rows && ny >= 0 && ny < cols && !territory.Contains((nx, ny)))
                {
                    if (board[nx, ny] == Owner.None)
                    {
                        territory.Add((nx, ny));
                        queue.Enqueue((nx, ny));
                    }
                    else
                    {
                        if (!territory.Any(t => board[t.Item1, t.Item2] == board[nx, ny]))
                        {
                            return Tuple.Create(Owner.None, new HashSet<(int, int)>());
                        }
                    }
                }
            }
        }

        return Tuple.Create(board[territory.First().Item1, territory.First().Item2], territory);
    }

    public Dictionary<Owner, HashSet<(int, int)>> Territories()
    {
        var territories = new Dictionary<Owner, HashSet<(int, int)>>();

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                if (board[i, j] == Owner.None)
                {
                    var territory = Territory((i, j));
                    if (territory.Item1 != Owner.None)
                    {
                        if (!territories.ContainsKey(territory.Item1))
                        {
                            territories[territory.Item1] = new HashSet<(int, int)>();
                        }
                        territories[territory.Item1].UnionWith(territory.Item2);
                    }
                }
            }
        }

        return territories;
    }
}