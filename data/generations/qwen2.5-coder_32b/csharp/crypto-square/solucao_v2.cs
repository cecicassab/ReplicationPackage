public static class CryptoSquare
{
    public static string Ciphertext(string plaintext)
    {
        // Normalize the input text
        string normalizedText = new string(plaintext.ToLower().Where(char.IsLetterOrDigit).ToArray());
        int length = normalizedText.Length;

        // Calculate the number of columns and rows
        int c = (int)Math.Ceiling(Math.Sqrt(length));
        int r = (int)Math.Ceiling((double)length / c);

        // Create the rectangle
        char[,] rectangle = new char[r, c];
        for (int i = 0; i < length; i++)
        {
            rectangle[i / c, i % c] = normalizedText[i];
        }

        // Read down the columns to create the ciphertext
        List<string> columns = new List<string>();
        for (int col = 0; col < c; col++)
        {
            string columnText = "";
            for (int row = 0; row < r; row++)
            {
                if (row * c + col < length)
                {
                    columnText += rectangle[row, col];
                }
            }
            columns.Add(columnText);
        }

        // Join the columns with spaces
        return string.Join(" ", columns);
    }
}