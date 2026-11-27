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
    private readonly int size;

    public GoCounting(string input)
    {
        var lines = input.Split('\n').Select(line => line.Trim()).ToArray();
        size = lines.Length;
        board = new Owner[size, size];

        for (int i = 0; i < size; i++)
        {
            for (int j = 0; j < size; j++)
            {
                switch (lines[i][j])
                {
                    case 'O':
                        board[i, j] = Owner.Black;
                        break;
                    case 'I':
                        board[i, j] = Owner.None;
                        break;
                    case ' ':
                        board[i, j] = Owner.White;
                        break;
                }
            }
        }
    }

    public Tuple<Owner, HashSet<(int, int)>> Territory((int, int) coord)
    {
        var (x, y) = coord;
        if (x < 0 || x >= size || y < 0 || y >= size || board[x, y] != Owner.None)
        {
            throw new ArgumentException("Invalid coordinate or non-empty intersection");
        }

        var territory = new HashSet<(int, int)>();
        var visited = new HashSet<(int, int)>();
        var queue = new Queue<(int, int)>();
        queue.Enqueue(coord);

        while (queue.Count > 0)
        {
            var (cx, cy) = queue.Dequeue();
            if (visited.Contains((cx, cy)))
                continue;

            visited.Add((cx, cy));
            territory.Add((cx, cy));

            foreach (var (dx, dy) in new[] { (-1, 0), (1, 0), (0, -1), (0, 1) })
            {
                var (nx, ny) = (cx + dx, cy + dy);
                if (nx >= 0 && nx < size && ny >= 0 && ny < size && board[nx, ny] != Owner.None)
                {
                    queue.Enqueue((nx, ny));
                }
            }
        }

        return new Tuple<Owner, HashSet<(int, int)>>(
            territory.Any(t => board[t.Item1, t.Item2] == Owner.White) ? Owner.White : Owner.Black,
            territory
        );
    }

    public Dictionary<Owner, HashSet<(int, int)>> Territories()
    {
        var territories = new Dictionary<Owner, HashSet<(int, int)>> { { Owner.Black, new HashSet<(int, int)>() }, { Owner.White, new HashSet<(int, int)>() } };

        for (int i = 0; i < size; i++)
        {
            for (int j = 0; j < size; j++)
            {
                if (board[i, j] == Owner.None)
                {
                    var territory = Territory((i, j));
                    territories[territory.Item1].UnionWith(territory.Item2);
                }
            }
        }

        return territories;
    }
}