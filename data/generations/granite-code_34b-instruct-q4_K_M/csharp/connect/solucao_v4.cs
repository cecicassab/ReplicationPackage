public enum ConnectWinner
{
    White,
    Black,
    None
}

public class Connect
{
    private string[] _input;

    public Connect(string[] input)
    {
        _input = input;
    }

    public ConnectWinner Result()
    {
        var winner = ConnectWinner.None;
        var rows = _input.Length;
        var columns = _input[0].Length;

        for (var row = 0; row < rows; row++)
        {
            var blackCount = 0;
            var whiteCount = 0;

            for (var column = 0; column < columns; column++)
            {
                if (_input[row][column] == 'X')
                {
                    blackCount++;
                }
                else if (_input[row][column] == 'O')
                {
                    whiteCount++;
                }
            }

            if (blackCount == columns || whiteCount == columns)
            {
                winner = blackCount == columns ? ConnectWinner.Black : ConnectWinner.White;
                break;
            }
        }

        for (var column = 0; column < columns; column++)
        {
            var blackCount = 0;
            var whiteCount = 0;

            for (var row = 0; row < rows; row++)
            {
                if (_input[row][column] == 'X')
                {
                    blackCount++;
                }
                else if (_input[row][column] == 'O')
                {
                    whiteCount++;
                }
            }

            if (blackCount == rows || whiteCount == rows)
            {
                winner = blackCount == rows ? ConnectWinner.Black : ConnectWinner.White;
                break;
            }
        }

        return winner;
    }
}