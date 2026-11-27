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

            foreach (var (neighborX, neighborY) in neighbors)
            {
                if (neighborX >= 0 && neighborX < rows && neighborY >= 0 && neighborY < cols)
                {
                    if (board[neighborX, neighborY] == Owner.None && !territory.Contains((neighborX, neighborY)))
                    {
                        territory.Add((neighborX, neighborY));
                        queue.Enqueue((neighborX, neighborY));
                    }
                }
            }
        }

        var borderStones = new HashSet<Owner>();
        foreach (var (tx, ty) in territory)
        {
            var neighbors = new List<(int, int)>
            {
                (tx - 1, ty),
                (tx + 1, ty),
                (tx, ty - 1),
                (tx, ty + 1)
            };

            foreach (var (neighborX, neighborY) in neighbors)
            {
                if (neighborX >= 0 && neighborX < rows && neighborY >= 0 && neighborY < cols)
                {
                    borderStones.Add(board[neighborX, neighborY]);
                }
            }
        }

        if (borderStones.Count == 1 && borderStones.Contains(Owner.None))
        {
            return Tuple.Create(Owner.None, territory);
        }

        return Tuple.Create(borderStones.Contains(Owner.Black) ? Owner.Black : Owner.White, territory);
    }

    public Dictionary<Owner, HashSet<(int, int)>> Territories()
    {
        var territories = new Dictionary<Owner, HashSet<(int, int)>>()
        {
            { Owner.None, new HashSet<(int, int)>() },
            { Owner.Black, new HashSet<(int, int)>() },
            { Owner.White, new HashSet<(int, int)>() }
        };

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                if (board[i, j] == Owner.None)
                {
                    var (owner, territory) = Territory((i, j));
                    territories[owner].UnionWith(territory);
                }
            }
        }

        return territories;
    }
}