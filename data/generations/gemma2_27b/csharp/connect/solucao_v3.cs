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
        // Check for horizontal connections
        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j < width - 2; j++)
            {
                if (board[i, j] != '.' && board[i, j] == board[i, j + 1] && board[i, j] == board[i, j + 2])
                {
                    return board[i, j] == 'O' ? ConnectWinner.White : ConnectWinner.Black;
                }
            }
        }

        // Check for vertical connections
        for (int j = 0; j < width; j++)
        {
            for (int i = 0; i < height - 2; i++)
            {
                if (board[i, j] != '.' && board[i, j] == board[i + 1, j] && board[i, j] == board[i + 2, j])
                {
                    return board[i, j] == 'O' ? ConnectWinner.White : ConnectWinner.Black;
                }
            }
        }

        // Check for diagonal connections (top-left to bottom-right)
        for (int i = 0; i < height - 2; i++)
        {
            for (int j = 0; j < width - 2; j++)
            {
                if (board[i, j] != '.' && board[i, j] == board[i + 1, j + 1] && board[i, j] == board[i + 2, j + 2])
                {
                    return board[i, j] == 'O' ? ConnectWinner.White : ConnectWinner.Black;
                }
            }
        }

        // Check for diagonal connections (bottom-left to top-right)
        for (int i = 2; i < height; i++)
        {
            for (int j = 0; j < width - 2; j++)
            {
                if (board[i, j] != '.' && board[i, j] == board[i - 1, j + 1] && board[i, j] == board[i - 2, j + 2])
                {
                    return board[i, j] == 'O' ? ConnectWinner.White : ConnectWinner.Black;
                }
            }
        }

        return ConnectWinner.None;
    }
}