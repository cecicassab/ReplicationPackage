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
    private int xCount;
    private int oCount;

    public TicTacToe(string[] rows)
    {
        if (rows.Length != 3)
            throw new ArgumentException("Board must have 3 rows.");

        board = new char[3, 3];
        xCount = 0;
        oCount = 0;

        for (int i = 0; i < 3; i++)
        {
            if (rows[i].Length != 3)
                throw new ArgumentException("Each row must have 3 characters.");

            for (int j = 0; j < 3; j++)
            {
                char cell = rows[i][j];
                if (cell == 'X')
                {
                    xCount++;
                }
                else if (cell == 'O')
                {
                    oCount++;
                }
                else if (cell != ' ')
                {
                    throw new ArgumentException("Invalid character in board.");
                }
                board[i, j] = cell;
            }
        }

        if (oCount > xCount || xCount > oCount + 1)
            throw new InvalidOperationException("Invalid turn order.");

        if (HasWinner('X') && xCount == oCount)
            throw new InvalidOperationException("Game continued after X won.");

        if (HasWinner('O') && xCount != oCount)
            throw new InvalidOperationException("Game continued after O won.");
    }

    public State State
    {
        get
        {
            if (HasWinner('X'))
                return State.Win;
            if (HasWinner('O'))
                return State.Win;
            if (xCount + oCount == 9)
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
}