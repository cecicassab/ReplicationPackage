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
    private readonly string[] board;
    private readonly int size;

    public GoCounting(string input)
    {
        board = input.Split('\n').Select(line => line.Trim()).ToArray();
        size = board.Length;
    }

    private bool IsValid(int x, int y)
    {
        return x >= 0 && x < size && y >= 0 && y < size;
    }

    private bool IsEmpty(int x, int y)
    {
        return board[x][y] == ' ';
    }

    private bool IsOwner(int x, int y, Owner owner)
    {
        return board[x][y] == owner.ToString()[0];
    }

    private void FloodFill(int x, int y, Owner owner, HashSet<(int, int)> territory)
    {
        if (!IsValid(x, y) || IsOwner(x, y, owner) || IsEmpty(x, y) || territory.Contains((x, y)))
        {
            return;
        }

        territory.Add((x, y));

        FloodFill(x + 1, y, owner, territory);
        FloodFill(x - 1, y, owner, territory);
        FloodFill(x, y + 1, owner, territory);
        FloodFill(x, y - 1, owner, territory);
    }

    public Tuple<Owner, HashSet<(int, int)>> Territory((int, int) coord)
    {
        var (x, y) = coord;
        if (!IsValid(x, y) || IsEmpty(x, y))
        {
            return new Tuple<Owner, HashSet<(int, int)>>(Owner.None, new HashSet<(int, int)>());
        }

        var owner = IsOwner(x, y, Owner.Black) ? Owner.Black : Owner.White;
        var territory = new HashSet<(int, int)>();

        FloodFill(x, y, owner, territory);

        return new Tuple<Owner, HashSet<(int, int)>>(owner, territory);
    }

    public Dictionary<Owner, HashSet<(int, int)>> Territories()
    {
        var territories = new Dictionary<Owner, HashSet<(int, int)>> { { Owner.Black, new HashSet<(int, int)>() }, { Owner.White, new HashSet<(int, int)>() } };

        for (int x = 0; x < size; x++)
        {
            for (int y = 0; y < size; y++)
            {
                if (IsEmpty(x, y))
                {
                    var territory = Territory((x, y)).Item2;
                    if (territory.Any())
                    {
                        var owner = Territory((x, y)).Item1;
                        territories[owner].UnionWith(territory);
                    }
                }
            }
        }

        return territories;
    }
}