public static class CryptoSquare
{
    public static string Ciphertext(string plaintext)
    {
        // Normalize the input text
        string normalized = new string(plaintext.ToLower().Where(char.IsLetterOrDigit).ToArray());
        int length = normalized.Length;

        // Determine the dimensions of the rectangle
        int c = (int)Math.Ceiling(Math.Sqrt(length));
        int r = (int)Math.Ceiling((double)length / c);

        // Create the rectangle
        char[,] rectangle = new char[r, c];
        for (int i = 0; i < length; i++)
        {
            rectangle[i / c, i % c] = normalized[i];
        }

        // Read down the columns to create the ciphertext
        List<char> ciphertext = new List<char>();
        for (int col = 0; col < c; col++)
        {
            for (int row = 0; row < r; row++)
            {
                if (row * c + col < length)
                {
                    ciphertext.Add(rectangle[row, col]);
                }
            }
            ciphertext.Add(' ');
        }

        // Remove the trailing space and return the result
        return new string(ciphertext.ToArray()).TrimEnd();
    }
}