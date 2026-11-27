public static class CryptoSquare
{
    public static string Ciphertext(string plaintext)
    {
        string normalizedText = new string(plaintext.Where(c => char.IsLetterOrDigit(c)).Select(c => char.ToLower(c)).ToArray());
        int length = normalizedText.Length;
        int columns = (int)Math.Ceiling(Math.Sqrt(length));
        int rows = (int)Math.Ceiling((double)length / columns);

        char[,] matrix = new char[rows, columns];

        int index = 0;
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < columns; j++)
            {
                if (index < length)
                {
                    matrix[i, j] = normalizedText[index];
                    index++;
                }
                else
                {
                    matrix[i, j] = ' ';
                }
            }
        }

        StringBuilder ciphertext = new StringBuilder();
        for (int j = 0; j < columns; j++)
        {
            for (int i = 0; i < rows; i++)
            {
                ciphertext.Append(matrix[i, j]);
            }
            ciphertext.Append(' ');
        }

        return ciphertext.ToString().Trim();
    }
}