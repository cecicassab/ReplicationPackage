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
        for (int y = 0; y < 19; y++)
        {
            for (int x = 0; x < 19; x++)
            {
                board[x, y] = Owner.None;
            }
        }
        var lines = input.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
        for (int y = 0; y < lines.Length; y++)
        {
            var chars = lines[y].ToCharArray();
            for (int x = 0; x < chars.Length; x++)
            {
                switch (chars[x])
                {
                    case 'B':
                        board[x, y] = Owner.Black;
                        break;
                    case 'W':
                        board[x, y] = Owner.White;
                        break;
                    case 'I':
                        board[x, y] = Owner.None;
                        break;
                    case 'O':
                        board[x, y] = Owner.None;
                        break;
                }
            }
        }
    }

    public Tuple<Owner, HashSet<(int, int)>> Territory((int, int) coord)
    {
        var owner = board[coord.Item1, coord.Item2];
        var territory = new HashSet<(int, int)>();
        var visited = new HashSet<(int, int)>();
        void dfs(int x, int y)
        {
            if (x < 0 || x >= 19 || y < 0 || y >= 19 || visited.Contains((x, y)))
            {
                return;
            }
            if (board[x, y] == owner)
            {
                territory.Add((x, y));
                visited.Add((x, y));
                dfs(x + 1, y);
                dfs(x - 1, y);
                dfs(x, y + 1);
                dfs(x, y - 1);
            }
        }
        dfs(coord.Item1, coord.Item2);
        return new Tuple<Owner, HashSet<(int, int)>>(owner, territory);
    }

    public Dictionary<Owner, HashSet<(int, int)>> Territories()
    {
        var territories = new Dictionary<Owner, HashSet<(int, int)>>();
        for (int y = 0; y < 19; y++)
        {
            for (int x = 0; x < 19; x++)
            {
                var owner = board[x, y];
                if (owner != Owner.None)
                {
                    if (!territories.ContainsKey(owner))
                    {
                        territories[owner] = new HashSet<(int, int)>();
                    }
                    territories[owner].Add((x, y));
                }
            }
        }
        return territories;
    }
}