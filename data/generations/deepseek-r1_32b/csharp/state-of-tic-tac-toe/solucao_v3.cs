To solve this problem, we need to determine the state of a Tic-Tac-Toe game based on a given board configuration. The possible states are Win, Draw, or Ongoing. Additionally, we need to validate if the board configuration is valid according to the rules of Tic-Tac-Toe.

### Approach
1. **Validation of Board Configuration**: 
   - Ensure the board has exactly 3 rows, each containing exactly 3 characters.
   - Check that the characters on the board are only 'X', 'O', or a space (' ').
   - Ensure the counts of 'X' and 'O' are valid. 'X' can be equal to 'O' or exactly one more than 'O'.
   - Verify that both players cannot have winning lines simultaneously.
   - Ensure that if 'X' has a winning line, the count of 'X' is exactly one more than 'O'.
   - Ensure that if 'O' has a winning line, the count of 'O' is equal to 'X'.

2. **Determine the Game State**:
   - Check if either player has a winning line.
   - If no one has a winning line, check if the board is full to determine a Draw.
   - If the board is neither full nor has a winning line, the game is Ongoing.

### Solution Code
```csharp
using System;

public class TicTacToe
{
    private char[,] _grid;
    private int _xCount;
    private int _oCount;

    public TicTacToe(string[] rows)
    {
        if (rows == null || rows.Length != 3)
        {
            throw new ArgumentException("Invalid number of rows.");
        }

        _grid = new char[3, 3];
        _xCount = 0;
        _oCount = 0;

        for (int i = 0; i < 3; i++)
        {
            string row = rows[i];
            if (row == null || row.Length != 3)
            {
                throw new ArgumentException("Each row must have exactly 3 characters.");
            }

            for (int j = 0; j < 3; j++)
            {
                char c = row[j];
                if (c != 'X' && c != 'O' && c != ' ')
                {
                    throw new ArgumentException("Invalid character in the board.");
                }

                _grid[i, j] = c;
                if (c == 'X')
                {
                    _xCount++;
                }
                else if (c == 'O')
                {
                    _oCount++;
                }
            }
        }

        // Validate counts
        if (_xCount != _oCount && _xCount != _oCount + 1)
        {
            throw new ArgumentException("Invalid number of X's and O's.");
        }