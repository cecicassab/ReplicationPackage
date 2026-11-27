public enum ConnectWinner
{
    White,
    Black,
    None
}

public class Connect
{
    private char[,] board;
    private int width;
    private int height;

    public Connect(string[] input)
    {
        height = input.Length;
        width = input[0].Length;
        board = new char[height, width];
        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j < width; j++)
            {
                board[i, j] = input[i][j];
            }
        }
    }
    
    public ConnectWinner Result()
    {
        // Check for horizontal win for 'X'
        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j < width - 4; j++)
            {
                if (board[i, j] == 'X' && board[i, j + 1] == 'X' && board[i, j + 2] == 'X' && board[i, j + 3] == 'X' && board[i, j + 4] == 'X')
                {
                    return ConnectWinner.Black;
                }
            }
        }

        // Check for vertical win for 'O'
        for (int j = 0; j < width; j++)
        {
            for (int i = 0; i < height - 4; i++)
            {
                if (board[i, j] == 'O' && board[i + 1, j] == 'O' && board[i + 2, j] == 'O' && board[i + 3, j] == 'O' && board[i + 4, j] == 'O')
                {
                    return ConnectWinner.White;
                }
            }
        }

        return ConnectWinner.None;
    }
}