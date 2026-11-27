public class TicTacToe
{
    private string[] _rows;

    public TicTacToe(string[] rows)
    {
        _rows = rows;
    }

    public State State
    {
        get
        {
            if (IsInvalid())
            {
                return State.Invalid;
            }

            if (IsDraw())
            {
                return State.Draw;
            }

            if (IsWin())
            {
                return State.Win;
            }

            return State.Ongoing;
        }
    }

    private bool IsInvalid()
    {
        // Check if the given board cannot be reached when turns are taken in the correct order
        // Check if the game was played after it already ended
        // Implement the logic to check for invalid boards
        // Return true if the board is invalid, false otherwise
    }

    private bool IsDraw()
    {
        // Implement the logic to check if the game ended in a draw
        // Return true if the game ended in a draw, false otherwise
    }

    private bool IsWin()
    {
        // Implement the logic to check if the game ended in a win
        // Return true if the game ended in a win, false otherwise
    }
}