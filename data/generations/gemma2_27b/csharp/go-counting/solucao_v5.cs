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
        string[] lines = input.Split('\n');
        int size = lines.Length;
        board = new Owner[size, size];
        for (int i = 0; i < size; i++)
        {
            for (int j = 0; j < size; j++)
            {
                switch (lines[i][j])
                {
                    case 'O':
                        board[i, j] = Owner.Black;
                        break;
                    case 'X':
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
        HashSet<(int, int)> territory = new HashSet<(int, int)>();
        Owner owner = Owner.None;
        if (board[coord.Item1, coord.Item2] == Owner.None)
        {
            owner = FloodFill(coord, territory);
        }
        return Tuple.Create(owner, territory);
    }

    public Dictionary<Owner, HashSet<(int, int)>> Territories()
    {
        Dictionary<Owner, HashSet<(int, int)>> territories = new Dictionary<Owner, HashSet<(int, int)>>();
        territories[Owner.Black] = new HashSet<(int, int)>();
        territories[Owner.White] = new HashSet<(int, int)>();

        for (int i = 0; i < board.GetLength(0); i++)
        {
            for (int j = 0; j < board.GetLength(1); j++)
            {
                if (board[i, j] == Owner.None)
                {
                    Tuple<Owner, HashSet<(int, int)>> territory = Territory((i, j));
                    if (territory.Item1 != Owner.None)
                    {
                        territories[territory.Item1].UnionWith(territory.Item2);
                    }
                }
            }
        }
        return territories;
    }

    private Owner FloodFill((int, int) coord, HashSet<(int, int)> territory)
    {
        Owner owner = Owner.None;
        if (coord.Item1 >= 0 && coord.Item1 < board.GetLength(0) && coord.Item2 >= 0 && coord.Item2 < board.GetLength(1))
        {
            if (board[coord.Item1, coord.Item2] == Owner.None)
            {
                territory.Add(coord);
                owner = FloodFill((coord.Item1 - 1, coord.Item2), territory);
                owner = FloodFill((coord.Item1 + 1, coord.Item2), territory);
                owner = FloodFill((coord.Item1, coord.Item2 - 1), territory);
                owner = FloodFill((coord.Item1, coord.Item2 + 1), territory);
            }
            else
            {
                owner = board[coord.Item1, coord.Item2];
            }
        }
        return owner;
    }
}