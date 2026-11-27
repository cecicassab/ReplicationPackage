public static class QueenAttack
{
    public static bool CanAttack(Queen white, Queen black)
    {
        // Check if queens are in the same row
        if (white.Row == black.Row)
        {
            return true;
        }

        // Check if queens are in the same column
        if (white.Column == black.Column)
        {
            return true;
        }

        // Check if queens are in the same diagonal
        int rowDifference = Math.Abs(white.Row - black.Row);
        int columnDifference = Math.Abs(white.Column - black.Column);

        if (rowDifference == columnDifference)
        {
            return true;
        }

        // If none of the above conditions are met, queens cannot attack each other
        return false;
    }

    public static Queen Create(int row, int column)
    {
        return new Queen(row, column);
    }
}