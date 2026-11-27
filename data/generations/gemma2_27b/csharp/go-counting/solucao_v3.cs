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
        Owner owner = ExploreTerritory(coord, territory);
        return new Tuple<Owner, HashSet<(int, int)>>(owner, territory);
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
                    territories[territory.Item1].UnionWith(territory.Item2);
                }
            }
        }
        return territories;
    }

    private Owner ExploreTerritory((int, int) coord, HashSet<(int, int)> territory)
    {
        int x = coord.Item1;
        int y = coord.Item2;
        if (x < 0 || x >= width || y < 0 || y >= height || board[y, x] != Owner.None)
        {
            return Owner.None;
        }

        territory.Add((x, y));

        Owner owner = ExploreTerritory((x + 1, y), territory);
        owner = owner == Owner.None ? ExploreTerritory((x - 1, y), territory) : owner;
        owner = owner == Owner.None ? ExploreTerritory((x, y + 1), territory) : owner;
        owner = owner == Owner.None ? ExploreTerritory((x, y - 1), territory) : owner;

        return owner;
    }
}