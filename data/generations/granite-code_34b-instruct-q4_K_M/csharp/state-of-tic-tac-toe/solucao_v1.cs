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
            if (!IsValid())
            {
                return State.Invalid;
            }

            if (IsDraw())
            {
                return State.Draw;
            }

            if (IsWin('X'))
            {
                return State.Win;
            }

            if (IsWin('O'))
            {
                return State.Win;
            }

            return State.Ongoing;
        }
    }

    private bool IsValid()
    {
        // Check if the given board can be reached when turns are taken in the correct order
        // Check if the game was played after it already ended
        // Implement the logic to check the validity of the board
        // Return true if the board is valid, otherwise return false
    }

    private bool IsDraw()
    {
        // Check if the entire grid is filled up
        // Implement the logic to check if the game ended in a draw
        // Return true if the game ended in a draw, otherwise return false
    }

    private bool IsWin(char player)
    {
        // Check if the player has won by placing three of their marks in a row, column, or along a diagonal of the grid
        // Implement the logic to check if the player has won
        // Return true if the player has won, otherwise return false
    }
}