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
        var lines = input.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
        for (int i = 0; i < lines.Length; i++)
        {
            var chars = lines[i].ToCharArray();
            for (int j = 0; j < chars.Length; j++)
            {
                switch (chars[j])
                {
                    case 'B':
                        board[i, j] = Owner.Black;
                        break;
                    case 'W':
                        board[i, j] = Owner.White;
                        break;
                    case 'I':
                        board[i, j] = Owner.None;
                        break;
                }
            }
        }
    }

    public Tuple<Owner, HashSet<(int, int)>> Territory((int, int) coord)
    {
        var owner = board[coord.Item1, coord.Item2];
        var territory = new HashSet<(int, int)>();
        var queue = new Queue<(int, int)>();
        queue.Enqueue(coord);
        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            if (territory.Contains(current))
            {
                continue;
            }
            territory.Add(current);
            var neighbors = new List<(int, int)>();
            if (current.Item1 > 0)
            {
                neighbors.Add((current.Item1 - 1, current.Item2));
            }
            if (current.Item1 < 18)
            {
                neighbors.Add((current.Item1 + 1, current.Item2));
            }
            if (current.Item2 > 0)
            {
                neighbors.Add((current.Item1, current.Item2 - 1));
            }
            if (current.Item2 < 18)
            {
                neighbors.Add((current.Item1, current.Item2 + 1));
            }
            foreach (var neighbor in neighbors)
            {
                if (board[neighbor.Item1, neighbor.Item2] == owner || (board[neighbor.Item1, neighbor.Item2] == Owner.None && !territory.Contains(neighbor)))
                {
                    queue.Enqueue(neighbor);
                }
            }
        }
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
                var queue = new Queue<(int, int)>();
                queue.Enqueue((i, j));
                while (queue.Count > 0)
                {
                    var current = queue.Dequeue();
                    if (territory.Contains(current))
                    {
                        continue;
                    }
                    territory.Add(current);
                    var neighbors = new List<(int, int)>();
                    if (current.Item1 > 0)
                    {
                        neighbors.Add((current.Item1 - 1, current.Item2));
                    }
                    if (current.Item1 < 18)
                    {
                        neighbors.Add((current.Item1 + 1, current.Item2));
                    }
                    if (current.Item2 > 0)
                    {
                        neighbors.Add((current.Item1, current.Item2 - 1));
                    }
                    if (current.Item2 < 18)
                    {
                        neighbors.Add((current.Item1, current.Item2 + 1));
                    }
                    foreach (var neighbor in neighbors)
                    {
                        if (board[neighbor.Item1, neighbor.Item2] == owner || (board[neighbor.Item1, neighbor.Item2] == Owner.None && !territory.Contains(neighbor)))
                        {
                            queue.Enqueue(neighbor);
                        }
                    }
                }
            }
        }
        return territories;
    }
}