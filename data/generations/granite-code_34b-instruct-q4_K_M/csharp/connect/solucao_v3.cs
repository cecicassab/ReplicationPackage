public class Connect
{
    private readonly string[] _input;

    public Connect(string[] input)
    {
        _input = input;
    }
    
    public ConnectWinner Result()
    {
        var black = new List<string>();
        var white = new List<string>();
        for (var i = 0; i < _input.Length; i++)
        {
            var line = _input[i];
            for (var j = 0; j < line.Length; j++)
            {
                var c = line[j];
                if (c == 'X')
                {
                    black.Add(i.ToString() + j);
                }
                else if (c == 'O')
                {
                    white.Add(i.ToString() + j);
                }
            }
        }

        if (black.Any(w => white.Contains(w)))
        {
            return ConnectWinner.None;
        }

        if (black.Any(w => black.Contains(w + 1)) && black.Any(w => black.Contains(w - 1)))
        {
            return ConnectWinner.Black;
        }

        if (white.Any(w => white.Contains(w + 1)) && white.Any(w => white.Contains(w - 1)))
        {
            return ConnectWinner.White;
        }

        return ConnectWinner.None;
    }
}