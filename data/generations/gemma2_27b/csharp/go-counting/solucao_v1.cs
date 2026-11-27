public enum Owner
{
    None,
    Black,
    White
}

public class GoCounting
{
    private Owner[,] board;
    private int width;
    private int height;

    public GoCounting(string input)
    {
        string[] lines = input.Split('\n');
        height = lines.Length;
        width = lines[0].Length;
        board = new Owner[height, width];

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                board[y, x] = lines[y][x] == 'O' ? Owner.Black : lines[y][x] == 'X' ? Owner.White : Owner.None;
            }
        }
    }

    public Tuple<Owner, HashSet<(int, int)>> Territory((int, int) coord)
    {
        HashSet<(int, int)> territory = new HashSet<(int, int)>();
        Owner owner = Owner.None;

        if (board[coord.Item1, coord.Item2] != Owner.None)
        {
            owner = board[coord.Item1, coord.Item2];
            FloodFill(coord, territory, owner);
        }

        return Tuple.Create(owner, territory);
    }

    public Dictionary<Owner, HashSet<(int, int)>> Territories()
    {
        Dictionary<Owner, HashSet<(int, int)>> territories = new Dictionary<Owner, HashSet<(int, int)>>();
        territories[Owner.Black] = new HashSet<(int, int)>();
        territories[Owner.White] = new HashSet<(int, int)>();

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (board[y, x] == Owner.None)
                {
                    Tuple<Owner, HashSet<(int, int)>> territory = Territory((x, y));
                    if (territory.Item1 != Owner.None)
                    {
                        territories[territory.Item1].UnionWith(territory.Item2);
                    }
                }
            }
        }

        return territories;
    }

    private void FloodFill((int, int) coord, HashSet<(int, int)> territory, Owner owner)
    {
        if (coord.Item1 < 0 || coord.Item1 >= height || coord.Item2 < 0 || coord.Item2 >= width || board[coord.Item1, coord.Item2] != Owner.None)
        {
            return;
        }

        territory.Add(coord);
        FloodFill((coord.Item1 - 1, coord.Item2), territory, owner);
        FloodFill((coord.Item1 + 1, coord.Item2), territory, owner);
        FloodFill((coord.Item1, coord.Item2 - 1), territory, owner);
        FloodFill((coord.Item1, coord.Item2 + 1), territory, owner);
    }
}