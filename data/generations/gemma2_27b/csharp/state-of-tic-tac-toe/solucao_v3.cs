public enum State
{
    Win,
    Draw,
    Ongoing,
    Invalid
}

public class TicTacToe
{
    private char[,] board;
    private int xCount;
    private int oCount;

    public TicTacToe(string[] rows)
    {
        board = new char[3, 3];
        xCount = 0;
        oCount = 0;

        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                char c = rows[i][j];
                if (c == 'X')
                {
                    xCount++;
                }
                else if (c == 'O')
                {
                    oCount++;
                }
                board[i, j] = c;
            }
        }

        if (xCount < oCount || (xCount - oCount) > 1)
        {
            throw new ArgumentException("Invalid board state: Incorrect turn order.");
        }
    }

    public State State
    {
        get
        {
            // Check for win conditions
            for (int i = 0; i < 3; i++)
            {
                if ((board[i, 0] == board[i, 1] && board[i, 1] == board[i, 2] && board[i, 0] != ' ') ||
                    (board[0, i] == board[1, i] && board[1, i] == board[2, i] && board[0, i] != ' '))
                {
                    return State.Win;
                }
            }

            if ((board[0, 0] == board[1, 1] && board[1, 1] == board[2, 2] && board[0, 0] != ' ') ||
                (board[0, 2] == board[1, 1] && board[1, 1] == board[2, 0] && board[0, 2] != ' '))
            {
                return State.Win;
            }

            // Check for draw
            if (xCount + oCount == 9)
            {
                return State.Draw;
            }

            return State.Ongoing;
        }
    }
}