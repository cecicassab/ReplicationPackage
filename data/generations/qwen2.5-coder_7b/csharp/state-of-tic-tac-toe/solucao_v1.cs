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
        if (rows.Length != 3 || rows.Any(row => row.Length != 3))
        {
            throw new ArgumentException("Invalid board size");
        }

        board = new char[3, 3];
        xCount = 0;
        oCount = 0;

        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                board[i, j] = rows[i][j];
                if (board[i, j] == 'X') xCount++;
                else if (board[i, j] == 'O') oCount++;
            }
        }

        if (xCount < oCount || xCount - oCount > 1)
        {
            throw new ArgumentException("Invalid turn order");
        }
    }
    
    public State State
    {
        get
        {
            if (IsWin('X')) return State.Win;
            if (IsWin('O')) return State.Win;
            if (xCount + oCount == 9) return State.Draw;
            return State.Ongoing;
        }
    }

    private bool IsWin(char player)
    {
        for (int i = 0; i < 3; i++)
        {
            if (board[i, 0] == player && board[i, 1] == player && board[i, 2] == player) return true;
            if (board[0, i] == player && board[1, i] == player && board[2, i] == player) return true;
        }

        if (board[0, 0] == player && board[1, 1] == player && board[2, 2] == player) return true;
        if (board[0, 2] == player && board[1, 1] == player && board[2, 0] == player) return true;

        return false;
    }
}