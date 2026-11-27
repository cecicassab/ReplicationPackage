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
    private string[] board;
    private int size;

    public GoCounting(string input)
    {
        board = input.Split('\n');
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

    private bool IsSameOwner(int x, int y, Owner owner)
    {
        return board[x][y] == owner.ToString()[0];
    }

    private void FloodFill(int x, int y, Owner owner, HashSet<(int, int)> territory)
    {
        if (!IsValid(x, y) || IsEmpty(x, y) || IsSameOwner(x, y, owner))
        {
            return;
        }

        territory.Add((x, y));
        board[x] = board[x].Substring(0, y) + owner.ToString()[0] + board[x].Substring(y + 1);

        FloodFill(x + 1, y, owner, territory);
        FloodFill(x - 1, y, owner, territory);
        FloodFill(x, y + 1, owner, territory);
        FloodFill(x, y - 1, owner, territory);
    }

    public Tuple<Owner, HashSet<(int, int)>> Territory((int, int) coord)
    {
        int x = coord.Item1;
        int y = coord.Item2;
        Owner owner = IsSameOwner(x, y, Owner.Black) ? Owner.Black : Owner.White;
        HashSet<(int, int)> territory = new HashSet<(int, int)>();

        FloodFill(x, y, owner, territory);

        return Tuple.Create(owner, territory);
    }

    public Dictionary<Owner, HashSet<(int, int)>> Territories()
    {
        Dictionary<Owner, HashSet<(int, int)>> territories = new Dictionary<Owner, HashSet<(int, int)>>()
        {
            { Owner.Black, new HashSet<(int, int)>() },
            { Owner.White, new HashSet<(int, int)>() }
        };

        for (int i = 0; i < size; i++)
        {
            for (int j = 0; j < size; j++)
            {
                if (IsEmpty(i, j))
                {
                    HashSet<(int, int)> territory = new HashSet<(int, int)>();
                    FloodFill(i, j, IsSameOwner(i, j, Owner.Black) ? Owner.Black : Owner.White, territory);
                    territories[IsSameOwner(i, j, Owner.Black) ? Owner.Black : Owner.White].UnionWith(territory);
                }
            }
        }

        return territories;
    }
}