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
        // Check for horizontal win for 'O'
        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j < width; j++)
            {
                if (board[i, j] == 'O')
                {
                    if (CheckHorizontalWin('O', i, j))
                    {
                        return ConnectWinner.White;
                    }
                }
            }
        }

        // Check for vertical win for 'X'
        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j < width; j++)
            {
                if (board[i, j] == 'X')
                {
                    if (CheckVerticalWin('X', i, j))
                    {
                        return ConnectWinner.Black;
                    }
                }
            }
        }

        return ConnectWinner.None;
    }

    private bool CheckHorizontalWin(char player, int row, int col)
    {
        int count = 1;
        int j = col + 1;
        while (j < width && board[row, j] == player)
        {
            count++;
            j++;
        }
        return count >= width;
    }

    private bool CheckVerticalWin(char player, int row, int col)
    {
        int count = 1;
        int i = row + 1;
        while (i < height && board[i, col] == player)
        {
            count++;
            i++;
        }
        return count >= height;
    }
}