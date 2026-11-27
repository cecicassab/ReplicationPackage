using System;
using System.Collections.Generic;

namespace GoCounting
{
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
            var lines = input.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < lines.Length; i++)
            {
                var line = lines[i];
                for (int j = 0; j < line.Length; j++)
                {
                    if (line[j] == 'B')
                    {
                        board[i, j] = Owner.Black;
                    }
                    else if (line[j] == 'W')
                    {
                        board[i, j] = Owner.White;
                    }
                }
            }
        }

        public Tuple<Owner, HashSet<(int, int)>> Territory((int, int) coord)
        {
            var owner = board[coord.Item1, coord.Item2];
            if (owner == Owner.None)
            {
                return new Tuple<Owner, HashSet<(int, int)>>((int)Owner.None, new HashSet<(int, int)>());
            }
            var territory = new HashSet<(int, int)>();
            var visited = new HashSet<(int, int)>();
            void dfs(int x, int y)
            {
                if (x < 0 || x >= 19 || y < 0 || y >= 19 || visited.Contains((x, y)) || board[x, y] != owner)
                {
                    return;
                }
                visited.Add((x, y));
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
            var territories = new Dictionary<Owner, HashSet<(int, int)>>();
            for (int i = 0; i < 19; i++)
            {
                for (int j = 0; j < 19; j++)
                {
                    var owner = board[i, j];
                    if (owner == Owner.None)
                    {
                        continue;
                    }
                    if (!territories.ContainsKey(owner))
                    {
                        territories[owner] = new HashSet<(int, int)>();
                    }
                    var territory = territories[owner];
                    var visited = new HashSet<(int, int)>();
                    void dfs(int x, int y)
                    {
                        if (x < 0 || x >= 19 || y < 0 || y >= 19 || visited.Contains((x, y)) || board[x, y] != owner)
                        {
                            return;
                        }
                        visited.Add((x, y));
                        territory.Add((x, y));
                        dfs(x - 1, y);
                        dfs(x + 1, y);
                        dfs(x, y - 1);
                        dfs(x, y + 1);
                    }
                    dfs(i, j);
                }
            }
            return territories;
        }
    }
}