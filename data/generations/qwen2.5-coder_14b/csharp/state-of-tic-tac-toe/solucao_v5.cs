using System;
using System.Collections.Generic;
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
            throw new ArgumentException("Invalid board size.");

        board = new char[size, size];
        for (int i = 0; i < size; i++)
        {
            if (rows[i].Length != size * 2 - 1)
                throw new ArgumentException("Invalid row size.");

            for (int j = 0; j < size; j++)
            {
                board[i, j] = rows[i][j * 2];
                if (board[i, j] != 'X' && board[i, j] != 'O' && board[i, j] != ' ')
                    throw new ArgumentException("Invalid character in board.");
            }
        }

        if (!IsValidBoard())
            throw new ArgumentException("Invalid board state.");
    }

    public State State
    {
        get
        {
            if (HasWon('X'))
                return State.Win;
            if (HasWon('O'))
                return State.Win;
            if (IsDraw())
                return State.Draw;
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
                    xCount++;
                else if (board[i, j] == 'O')
                    oCount++;
            }
        }

        if (oCount > xCount || xCount - oCount > 1)
            return false;

        return true;
    }

    private bool HasWon(char player)
    {
        // Check rows and columns
        for (int i = 0; i < size; i++)
        {
            if (board[i, 0] == player && board[i, 1] == player && board[i, 2] == player)
                return true;
            if (board[0, i] == player && board[1, i] == player && board[2, i] == player)
                return true;
        }

        // Check diagonals
        if (board[0, 0] == player && board[1, 1] == player && board[2, 2] == player)
            return true;
        if (board[0, 2] == player && board[1, 1] == player && board[2, 0] == player)
            return true;

        return false;
    }

    private bool IsDraw()
    {
        for (int i = 0; i < size; i++)
        {
            for (int j = 0; j < size; j++)
            {
                if (board[i, j] == ' ')
                    return false;
            }
        }
        return true;
    }
}