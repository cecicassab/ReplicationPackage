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
            if (winner != ConnectWinner.None)
            {
                break;
            }

            for (var column = 0; column < columns; column++)
            {
                if (_input[row][column] == 'O')
                {
                    if (row == 0 && column == 0)
                    {
                        winner = ConnectWinner.White;
                    }
                    else if (row == 0 && column == columns - 1)
                    {
                        winner = ConnectWinner.Black;
                    }
                    else if (row == rows - 1 && column == 0)
                    {
                        winner = ConnectWinner.Black;
                    }
                    else if (row == rows - 1 && column == columns - 1)
                    {
                        winner = ConnectWinner.White;
                    }
                }
            }
        }

        return winner;
    }
}