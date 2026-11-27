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
    private Owner[,] board;

    public GoCounting(string input)
    {
        board = new Owner[19, 19];
        for (int i = 0; i < 19; i++)
        {
            for (int j = 0; j < 19; j++)
            {
                board[i, j] = Owner.None;
            }
        }
        string[] lines = input.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);
        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i];
            for (int j = 0; j < line.Length; j++)
            {
                char c = line[j];
                if (c == 'B')
                {
                    board[i, j] = Owner.Black;
                }
                else if (c == 'W')
                {
                    board[i, j] = Owner.White;
                }
            }
        }
    }

    public Tuple<Owner, HashSet<(int, int)>> Territory((int, int) coord)
    {
        Owner owner = board[coord.Item1, coord.Item2];
        if (owner == Owner.None)
        {
            return new Tuple<Owner, HashSet<(int, int)>>((Owner)0, new HashSet<(int, int)>());
        }
        HashSet<(int, int)> territory = new HashSet<(int, int)>();
        void dfs(int x, int y)
        {
            if (x < 0 || x >= 19 || y < 0 || y >= 19 || board[x, y] != owner || territory.Contains((x, y)))
            {
                return;
            }
            territory.Add((x, y));
            dfs(x - 1, y);
            dfs(x + 1, y);
            dfs(x, y - 1);
            dfs(x, y + 1);
        }
        dfs(coord.Item1, coord.Item2);
        return new Tuple<Owner, HashSet<(int, int)>>(owner, territory);
    }

    public Dictionary<Owner, HashSet<(int, int)>> Territories()
    {
        Dictionary<Owner, HashSet<(int, int)>> territories = new Dictionary<Owner, HashSet<(int, int)>>();
        for (int i = 0; i < 19; i++)
        {
            for (int j = 0; j < 19; j++)
            {
                Owner owner = board[i, j];
                if (owner != Owner.None)
                {
                    if (!territories.ContainsKey(owner))
                    {
                        territories[owner] = new HashSet<(int, int)>();
                    }
                    void dfs(int x, int y)
                    {
                        if (x < 0 || x >= 19 || y < 0 || y >= 19 || board[x, y] != owner || territories[owner].Contains((x, y)))
                        {
                            return;
                        }
                        territories[owner].Add((x, y));
                        dfs(x - 1, y);
                        dfs(x + 1, y);
                        dfs(x, y - 1);
                        dfs(x, y + 1);
                    }
                    dfs(i, j);
                }
            }
        }
        return territories;
    }
}