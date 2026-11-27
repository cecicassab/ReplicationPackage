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
                if (board[i][j] == 'O')
                {
                    HashSet<(int, int)> territory = new HashSet<(int, int)>();
                    FloodFill(i, j, board[i][j] == 'B' ? Owner.Black : Owner.White, territory);

                    if (territory.Count > 0)
                    {
                        territories[board[i][j] == 'B' ? Owner.Black : Owner.White].UnionWith(territory);
                    }
                }
            }
        }

        return territories;
    }
}