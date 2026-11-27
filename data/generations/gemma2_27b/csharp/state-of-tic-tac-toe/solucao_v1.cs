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

        if (!IsValidBoard())
        {
            throw new ArgumentException("Invalid board state.");
        }
    }

    public State State
    {
        get
        {
            if (HasWon('X'))
            {
                return State.Win;
            }
            else if (HasWon('O'))
            {
                return State.Win;
            }
            else if (IsDraw())
            {
                return State.Draw;
            }
            else
            {
                return State.Ongoing;
            }
        }
    }

    private bool IsValidBoard()
    {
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

        return (xCount == oCount || xCount == oCount + 1) && !HasWon('O');
    }

    private bool HasWon(char player)
    {
        // Check rows
        for (int i = 0; i < 3; i++)
        {
            if (board[i, 0] == player && board[i, 1] == player && board[i, 2] == player)
            {
                return true;
            }
        }

        // Check columns
        for (int j = 0; j < 3; j++)
        {
            if (board[0, j] == player && board[1, j] == player && board[2, j] == player)
            {
                return true;
            }
        }

        // Check diagonals
        if ((board[0, 0] == player && board[1, 1] == player && board[2, 2] == player) ||
            (board[0, 2] == player && board[1, 1] == player && board[2, 0] == player))
        {
            return true;
        }

        return false;
    }

    private bool IsDraw()
    {
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                if (board[i, j] == ' ')
                {
                    return false;
                }
            }
        }
        return true;
    }
}