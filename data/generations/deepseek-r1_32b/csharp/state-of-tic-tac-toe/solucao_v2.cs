To solve this problem, we need to determine the state of a Tic-Tac-Toe game based on a given 3x3 board configuration. The possible states are Win, Draw, Ongoing, or Invalid. The solution must validate the board configuration and determine the game state accordingly.

### Approach
1. **Parse the Board**: Convert the input string array into a 3x3 grid for easier manipulation.
2. **Count Marks**: Count the number of 'X' and 'O' marks on the board.
3. **Validate Turn Order**: Ensure that the number of 'X' marks is either equal to or exactly one more than the number of 'O' marks.
4. **Check for Invalid Wins**: Ensure that both players cannot win simultaneously and that the counts of marks are correct if either player has won.
5. **Check for Continued Play After Win**: Ensure that no moves were made after a player has already won.
6. **Determine Game State**: Based on the above validations, determine if the game is ongoing, a draw, or a win.

### Solution Code
```csharp
using System;

public enum State
{
    Win,
    Draw,
    Ongoing,
    Invalid
}

public class TicTacToe
{
    private char[,] grid;
    private State state;

    public TicTacToe(string[] rows)
    {
        if (rows.Length != 3)
        {
            throw new ArgumentException("Invalid board: must have exactly 3 rows.");
        }

        grid = new char[3, 3];
        for (int i = 0; i < 3; i++)
        {
            if (rows[i].Length != 3)
            {
                throw new ArgumentException("Invalid board: each row must have exactly 3 characters.");
            }
            for (int j = 0; j < 3; j++)
            {
                char c = rows[i][j];
                if (c != 'X' && c != 'O' && c != ' ')
                {
                    throw new ArgumentException("Invalid character in board.");
                }
                grid[i, j] = c;
            }
        }

        int xCount = 0, oCount = 0;
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                if (grid[i, j] == 'X')
                {
                    xCount++;
                }
                else if (grid[i, j] == 'O')
                {
                    oCount++;
                }
            }
        }

        if (xCount != oCount && xCount != oCount + 1)
        {
            throw new ArgumentException("Invalid board: incorrect number of X's and O's.");
        }

        bool xWins = IsWinner('X');
        bool oWins = IsWinner('O');

        if (xWins && oWins)
        {
            throw new ArgumentException("Invalid board: both players cannot win.");
        }

        if (xWins && xCount != oCount + 1)
        {
            throw new ArgumentException("Invalid board: X wins but counts are incorrect.");
        }

        if (oWins && xCount != oCount)
        {
            throw new ArgumentException("Invalid board: O wins but counts are incorrect.");
        }

        if (xWins)
        {
            if (xCount + oCount > 5)
            {
                throw new ArgumentException("Invalid board: game continued after X's win.");
            }
        }

        if (oWins)
        {
            if (xCount + oCount > 6)
            {
                throw new ArgumentException("Invalid board: game continued after O's win.");
            }
        }

        if (xWins || oWins)
        {
            state = State.Win;
        }
        else if (xCount + oCount == 9)
        {
            state = State.Draw;
        }
        else
        {
            state = State.Ongoing;
        }
    }

    public State State
    {
        get { return state; }
    }

    private bool IsWinner(char player)
    {
        // Check rows
        for (int i = 0; i < 3; i++)
        {
            if (grid[i, 0] == player && grid[i, 1] == player && grid[i, 2] == player)
            {
                return true;
            }
        }

        // Check columns
        for (int j = 0; j < 3; j++)
        {
            if (grid[0, j] == player && grid[1, j] == player && grid[2, j] == player)
            {
                return true;
            }
        }

        // Check diagonals
        if (grid[0, 0] == player && grid[1