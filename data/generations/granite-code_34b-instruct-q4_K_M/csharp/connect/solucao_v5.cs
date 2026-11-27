public class Connect
{
    private readonly string[] _input;

    public Connect(string[] input)
    {
        _input = input;
    }

    public ConnectWinner Result()
    {
        var rows = _input.Length;
        var columns = _input[0].Length;

        var whiteCount = 0;
        var blackCount = 0;

        for (var row = 0; row < rows; row++)
        {
            for (var column = 0; column < columns; column++)
            {
                var piece = _input[row][column];
                if (piece == 'O')
                {
                    whiteCount++;
                }
                else if (piece == 'X')
                {
                    blackCount++;
                }
            }
        }

        if (whiteCount > blackCount)
        {
            return ConnectWinner.White;
        }
        else if (blackCount > whiteCount)
        {
            return ConnectWinner.Black;
        }
        else
        {
            return ConnectWinner.None;
        }
    }
}