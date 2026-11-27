using System;
using System.Linq;

public enum State
{
    Win,
    Draw,
    Ongoing,
    Invalid
}

public class TicTacToe
{
    private readonly char[,] board = new char[3, 3];

    public TicTacToe(string[] rows)
    {
        if (rows.Length != 3)
            throw new ArgumentException("Invalid board size.");

        for (int i = 0; i < 3; i++)
        {
            if (rows[i].Length != 3)
                throw new ArgumentException("Invalid row length.");

            for (int j = 0; j < 3; j++)
            {
                char cell = rows[i][j];
                if (cell != 'X' && cell != 'O' && cell != ' ')
                    throw new ArgumentException("Invalid cell character.");

                board[i, j] = cell;
            }
        }

        if (!IsValidBoard())
            throw new InvalidOperationException("Invalid board state.");
    }

    public State State
    {
        get
        {
            if (HasWinner('X'))
                return State.Win;
            if (HasWinner('O'))
                return State.Win;
            if (IsBoardFull())
                return State.Draw;
            return State.Ongoing;
        }
    }

    private bool HasWinner(char player)
    {
        for (int i = 0; i < 3; i++)
        {
            if (board[i, 0] == player && board[i, 1] == player && board[i, 2] == player)
                return true;
            if (board[0, i] == player && board[1, i] == player && board[2, i] == player)
                return true;
        }

        if (board[0, 0] == player && board[1, 1] == player && board[2, 2] == player)
            return true;
        if (board[0, 2] == player && board[1, 1] == player && board[2, 0] == player)
            return true;

        return false;
    }

    private bool IsBoardFull()
    {
        for (int i = 0; i < 3; i++)
            for (int j = 0; j < 3; j++)
                if (board[i, j] == ' ')
                    return false;
        return true;
    }

    private bool IsValidBoard()
    {
        int xCount = 0;
        int oCount = 0;

        for (int i = 0; i < 3; i++)
            for (int j = 0; j < 3; j++)
            {
                if (board[i, j] == 'X')
                    xCount++;
                else if (board[i, j] == 'O')
                    oCount++;
            }

        if (xCount < oCount || xCount > oCount + 1)
            return false;

        if (HasWinner('X') && HasWinner('O'))
            return false;

        if (HasWinner('X') && xCount == oCount)
            return false;

        if (HasWinner('O') && xCount > oCount)
            return false;

        return true;
    }
}