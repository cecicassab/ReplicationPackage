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
        var lines = input.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
        rows = lines.Length;
        cols = lines[0].Length;
        board = new Owner[rows, cols];

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                switch (lines[i][j])
                {
                    case 'B':
                        board[i, j] = Owner.Black;
                        break;
                    case 'W':
                        board[i, j] = Owner.White;
                        break;
                    default:
                        board[i, j] = Owner.None;
                        break;
                }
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
            var (currentX, currentY) = queue.Dequeue();

            var neighbors = new List<(int, int)>
            {
                (currentX - 1, currentY),
                (currentX + 1, currentY),
                (currentX, currentY - 1),
                (currentX, currentY + 1)
            };

            foreach (var neighbor in neighbors)
            {
                var (nx, ny) = neighbor;
                if (nx >= 0 && nx < rows && ny >= 0 && ny < cols && !territory.Contains(neighbor))
                {
                    if (board[nx, ny] == Owner.None)
                    {
                        territory.Add(neighbor);
                        queue.Enqueue(neighbor);
                    }
                    else if (board[nx, ny] != board[x, y])
                    {
                        return Tuple.Create(Owner.None, new HashSet<(int, int)>());
                    }
                }
            }
        }

        return Tuple.Create(board[x, y], territory);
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