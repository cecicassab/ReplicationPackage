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
    private readonly char[,] board;
    private readonly int size = 3;

    public TicTacToe(string[] rows)
    {
        if (rows.Length != size)
        {
            throw new ArgumentException("Invalid board size");
        }

        board = new char[size, size];
        for (int i = 0; i < size; i++)
        {
            if (rows[i].Length != size * 2 - 1)
            {
                throw new ArgumentException("Invalid row length");
            }

            for (int j = 0; j < size; j++)
            {
                board[i, j] = rows[i][j * 2];
            }
        }

        if (!IsValidBoard())
        {
            throw new ArgumentException("Invalid board state");
        }
    }

    public State State
    {
        get
        {
            if (HasWinner('X'))
            {
                return State.Win;
            }
            if (HasWinner('O'))
            {
                return State.Win;
            }
            if (IsBoardFull())
            {
                return State.Draw;
            }
            return State.Ongoing;
        }
    }

    private bool IsValidBoard()
    {
        int xCount = 0, oCount = 0;
        for (int i = 0; i < size; i++)
        {
            for (int j = 0; j < size; j++)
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

        return xCount == oCount || xCount == oCount + 1;
    }

    private bool HasWinner(char player)
    {
        // Check rows
        for (int i = 0; i < size; i++)
        {
            if (board[i, 0] == player && board[i, 1] == player && board[i, 2] == player)
            {
                return true;
            }
        }

        // Check columns
        for (int j = 0; j < size; j++)
        {
            if (board[0, j] == player && board[1, j] == player && board[2, j] == player)
            {
                return true;
            }
        }

        // Check diagonals
        if (board[0, 0] == player && board[1, 1] == player && board[2, 2] == player)
        {
            return true;
        }
        if (board[0, 2] == player && board[1, 1] == player && board[2, 0] == player)
        {
            return true;
        }

        return false;
    }

    private bool IsBoardFull()
    {
        for (int i = 0; i < size; i++)
        {
            for (int j = 0; j < size; j++)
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