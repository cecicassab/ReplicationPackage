public static class CryptoSquare
{
    public static string Ciphertext(string plaintext)
    {
        // Normalize the plaintext
        string normalized = new string(plaintext.Where(char.IsLetterOrDigit).ToArray()).ToLower();

        // Calculate the dimensions of the rectangle
        int length = normalized.Length;
        int c = (int)Math.Ceiling(Math.Sqrt(length));
        int r = (int)Math.Floor(Math.Sqrt(length));

        // Ensure the rectangle is as square as possible
        if (r * c < length)
        {
            r++;
        }

        // Pad the normalized text to fit the rectangle
        normalized = normalized.PadRight(r * c);

        // Create the encoded message by reading down the columns
        char[,] rectangle = new char[r, c];
        for (int i = 0; i < length; i++)
        {
            rectangle[i / c, i % c] = normalized[i];
        }

        StringBuilder ciphertext = new StringBuilder();
        for (int j = 0; j < c; j++)
        {
            for (int i = 0; i < r; i++)
            {
                ciphertext.Append(rectangle[i, j]);
            }
            ciphertext.Append(' ');
        }

        // Remove the trailing space
        return ciphertext.ToString().Trim();
    }
}