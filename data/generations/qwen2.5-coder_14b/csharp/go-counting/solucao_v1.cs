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

        var owner = GetTerritoryOwner(territory);
        return Tuple.Create(owner, territory);
    }

    private Owner GetTerritoryOwner(HashSet<(int, int)> territory)
    {
        var owners = new HashSet<Owner>();

        foreach (var (x, y) in territory)
        {
            var neighbors = new List<(int, int)>
            {
                (x - 1, y),
                (x + 1, y),
                (x, y - 1),
                (x, y + 1)
            };

            foreach (var (neighborX, neighborY) in neighbors)
            {
                if (neighborX >= 0 && neighborX < rows && neighborY >= 0 && neighborY < cols)
                {
                    owners.Add(board[neighborX, neighborY]);
                }
            }
        }

        owners.Remove(Owner.None);

        if (owners.Count == 1)
        {
            return owners.Single();
        }

        return Owner.None;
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
                    var territory = Territory((i, j)).Item2;
                    var owner = GetTerritoryOwner(territory);

                    if (owner != Owner.None)
                    {
                        if (!territories.ContainsKey(owner))
                        {
                            territories[owner] = new HashSet<(int, int)>();
                        }

                        territories[owner].UnionWith(territory);
                    }
                }
            }
        }

        return territories;
    }
}