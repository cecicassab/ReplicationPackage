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

    public TicTacToe(string[] rows)
    {
        if (rows.Length != 3)
        {
            throw new ArgumentException("Invalid board size.");
        }

        board = new char[3, 3];
        for (int i = 0; i < 3; i++)
        {
            if (rows[i].Length != 3)
            {
                throw new ArgumentException("Invalid row size.");
            }

            for (int j = 0; j < 3; j++)
            {
                board[i, j] = rows[i][j];
                if (board[i, j] != 'X' && board[i, j] != 'O' && board[i, j] != ' ')
                {
                    throw new ArgumentException("Invalid board character.");
                }
            }
        }
    }

    public State State
    {
        get
        {
            // Check for win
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
            bool isFull = true;
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if (board[i, j] == ' ')
                    {
                        isFull = false;
                    }
                }
            }

            if (isFull)
            {
                return State.Draw;
            }

            // Check for invalid board state (wrong turn order)
            int xCount = 0;
            int oCount = 0;
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if (board[i, j] == 'X')
                    {
                        xCount++;
                    }
                    else if (board[i, j] == 'O')
                    {
                        oCount++;
                    }
                }
            }

            if (oCount > xCount || xCount - oCount > 1)
            {
                return State.Invalid;
            }

            return State.Ongoing;
        }
    }
}