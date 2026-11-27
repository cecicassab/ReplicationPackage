public class Queen
{
    public Queen(int row, int column)
    {
        Row = row;
        Column = column;
    }

    public int Row { get; }
    public int Column { get; }
}

public static class QueenAttack
{
    public static bool CanAttack(Queen white, Queen black)
    {
        // Check if they are in the same row
        if (white.Row == black.Row)
        {
            return true;
        }
        
        // Check if they are in the same column
        if (white.Column == black.Column)
        {
            return true;
        }
        
        // Check if they are in the same diagonal
        if (Math.Abs(white.Row - black.Row) == Math.Abs(white.Column - black.Column))
        {
            return true;
        }
        
        // If none of the above conditions are met, they cannot attack each other
        return false;
    }

    public static Queen Create(int row, int column)
    {
        return new Queen(row, column);
    }
}