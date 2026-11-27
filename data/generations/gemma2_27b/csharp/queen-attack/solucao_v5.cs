public static class QueenAttack
{
    public static bool CanAttack(Queen white, Queen black)
    {
        return white.Row == black.Row ||
               white.Column == black.Column ||
               Math.Abs(white.Row - black.Row) == Math.Abs(white.Column - black.Column);
    }

    public static Queen Create(int row, int column)
    {
        return new Queen(row, column);
    }
}