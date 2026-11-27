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
        if (white.Row == black.Row)
            return true;
        if (white.Column == black.Column)
            return true;
        int rowDiff = Math.Abs(white.Row - black.Row);
        int colDiff = Math.Abs(white.Column - black.Column);
        return rowDiff == colDiff;
    }

    public static Queen Create(int row, int column)
    {
        return new Queen(row, column);
    }
}