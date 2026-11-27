public class TicTacToe
{
    private readonly string[] _rows;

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
            else if (IsDraw())
            {
                return State.Draw;
            }
            else if (IsWin())
            {
                return State.Win;
            }
            else
            {
                return State.Ongoing;
            }
        }
    }

    private bool IsInvalid()
    {
        // Implement the logic to check if the given board is invalid
        // Return true if it is invalid, false otherwise
    }

    private bool IsDraw()
    {
        // Implement the logic to check if the game ended in a draw
        // Return true if it is a draw, false otherwise
    }

    private bool IsWin()
    {
        // Implement the logic to check if the game ended in a win
        // Return true if it is a win, false otherwise
    }
}