using System;
using System.Collections.Generic;
using System.Linq;

namespace GoCounting
{
    public class GoCounting
    {
        private Owner[,] board;
        private Dictionary<Owner, HashSet<(int, int)>> territories;

        public GoCounting(string input)
        {
            board = ParseInput(input);
            territories = new Dictionary<Owner, HashSet<(int, int)>>();
        }

        public Tuple<Owner, HashSet<(int, int)>> Territory((int, int) coord)
        {
            Owner owner = board[coord.Item1, coord.Item2];
            if (territories.ContainsKey(owner))
            {
                return new Tuple<Owner, HashSet<(int, int)>>(owner, territories[owner]);
            }
            else
            {
                var territory = new HashSet<(int, int)>();
                Encircle(coord, owner, territory);
                territories[owner] = territory;
                return new Tuple<Owner, HashSet<(int, int)>>(owner, territory);
            }
        }

        public Dictionary<Owner, HashSet<(int, int)>> Territories()
        {
            foreach (var territory in territories)
            {
                return territories;
            }
            foreach (Owner owner in Enum.GetValues(typeof(Owner)))
            {
                for (int i = 0; i < board.GetLength(0); i++)
                {
                    for (int j = 0; j < board.GetLength(1); j++)
                    {
                        if (board[i, j] == owner)
                        {
                            var coord = new Tuple<int, int>(i, j);
                            if (!territories.ContainsKey(owner))
                            {
                                var territory = new HashSet<(int, int)>();
                                Encircle(coord, owner, territory);
                                territories[owner] = territory;
                            }
                        }
                    }
                }
            }
            return territories;
        }

        private Owner[,] ParseInput(string input)
        {
            string[] lines = input.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);
            Owner[,] board = new Owner[lines.Length, lines[0].Length];
            for (int i = 0; i < lines.Length; i++)
            {
                for (int j = 0; j < lines[i].Length; j++)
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
            return board;
        }

        private void Encircle((int, int) coord, Owner owner, HashSet<(int, int)> territory)
        {
            if (territory.Contains(coord))
            {
                return;
            }
            territory.Add(coord);
            int i = coord.Item1;
            int j = coord.Item2;
            if (i > 0)
            {
                if (board[i - 1, j] == owner)
                {
                    Encircle(new Tuple<int, int>(i - 1, j), owner, territory);
                }
            }
            if (i < board.GetLength(0) - 1)
            {
                if (board[i + 1, j] == owner)
                {
                    Encircle(new Tuple<int, int>(i + 1, j), owner, territory);
                }
            }
            if (j > 0)
            {
                if (board[i, j - 1] == owner)
                {
                    Encircle(new Tuple<int, int>(i, j - 1), owner, territory);
                }
            }
            if (j < board.GetLength(1) - 1)
            {
                if (board[i, j + 1] == owner)
                {
                    Encircle(new Tuple<int, int>(i, j + 1), owner, territory);
                }
            }
        }
    }
}