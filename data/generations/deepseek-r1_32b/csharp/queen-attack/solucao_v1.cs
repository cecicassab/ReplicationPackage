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
        int whiteRow = white.Row;
        int whiteCol = white.Column;
        int blackRow = black.Row;
        int blackCol = black.Column;

        if (whiteRow == blackRow)
            return true;

        if (whiteCol == blackCol)
            return true;

        if (Math.Abs(whiteRow - blackRow) == Math.Abs(whiteCol - blackCol))
            return true;

        return false;
    }

    public static Queen Create(int row, int column)
    {
        return new Queen(row, column);
    }
}