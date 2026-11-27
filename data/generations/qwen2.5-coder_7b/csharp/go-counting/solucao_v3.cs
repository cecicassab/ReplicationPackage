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

    private void FloodFill(int x, int y, Owner owner, HashSet<(int, int)> territory)
    {
        if (!IsValid(x, y) || board[x][y] != 'O' || territory.Contains((x, y)))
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
        int x = coord.Item1;
        int y = coord.Item2;
        Owner owner = board[x][y] == 'B' ? Owner.Black : Owner.White;
        HashSet<(int, int)> territory = new HashSet<(int, int)>();

        FloodFill(x, y, owner, territory);

        return new Tuple<Owner, HashSet<(int, int)>>(owner, territory);
    }

    public Dictionary<Owner, HashSet<(int, int)>> Territories()
    {
        Dictionary<Owner, HashSet<(int, int)>> territories = new Dictionary<Owner, HashSet<(int, int)>>()
        {
            { Owner.Black, new HashSet<(int, int)>() },
            { Owner.White, new HashSet<(int, int)>() }
        };

        for (int x = 0; x < size; x++)
        {
            for (int y = 0; y < size; y++)
            {
                if (board[x][y] == 'O')
                {
                    var territory = Territory((x, y));
                    territories[territory.Item1].UnionWith(territory.Item2);
                }
            }
        }

        return territories;
    }
}