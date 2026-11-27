public static class CryptoSquare
{
    public static string Ciphertext(string plaintext)
    {
        plaintext = new string(plaintext.Where(c => char.IsLetterOrDigit(c)).ToArray()).ToLower();
        int length = plaintext.Length;
        int cols = (int)Math.Ceiling(Math.Sqrt(length));
        int rows = (int)Math.Ceiling((double)length / cols);

        char[,] matrix = new char[rows, cols];
        int index = 0;
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                if (index < length)
                {
                    matrix[i, j] = plaintext[index];
                    index++;
                }
                else
                {
                    matrix[i, j] = ' ';
                }
            }
        }

        string ciphertext = "";
        for (int j = 0; j < cols; j++)
        {
            for (int i = 0; i < rows; i++)
            {
                ciphertext += matrix[i, j];
            }
            ciphertext += " ";
        }

        return ciphertext.Trim();
    }
}