public enum ConnectWinner
{
    White,
    Black,
    None
}

public class Connect
{
    private string[] board;

    public Connect(string[] input)
    {
        board = input;
    }
    
    public ConnectWinner Result()
    {
        int whiteCount = 0;
        int blackCount = 0;
        foreach (var line in board)
        {
            foreach (var c in line)
            {
                if (c == 'O')
                {
                    whiteCount++;
                }
                else if (c == 'X')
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