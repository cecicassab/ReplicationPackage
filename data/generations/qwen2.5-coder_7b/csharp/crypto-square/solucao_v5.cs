public static class CryptoSquare
{
    public static string Ciphertext(string plaintext)
    {
        plaintext = new string(plaintext.Where(char.IsLetterOrDigit).ToArray()).ToLower();
        int length = plaintext.Length;
        int c = (int)Math.Ceiling(Math.Sqrt(length));
        int r = (int)Math.Floor(Math.Sqrt(length));

        if (r * c < length) r++;

        char[,] matrix = new char[r, c];
        int index = 0;

        for (int i = 0; i < r; i++)
        {
            for (int j = 0; j < c; j++)
            {
                if (index < length)
                {
                    matrix[i, j] = plaintext[index++];
                }
                else
                {
                    matrix[i, j] = ' ';
                }
            }
        }

        StringBuilder ciphertext = new StringBuilder();
        for (int j = 0; j < c; j++)
        {
            for (int i = 0; i < r; i++)
            {
                if (matrix[i, j] != ' ')
                {
                    ciphertext.Append(matrix[i, j]);
                }
            }
            if (j < c - 1)
            {
                ciphertext.Append(' ');
            }
        }

        return ciphertext.ToString();
    }
}