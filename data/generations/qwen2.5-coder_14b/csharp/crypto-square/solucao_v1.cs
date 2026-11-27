using System;
using System.Text;
using System.Linq;

public static class CryptoSquare
{
    public static string Ciphertext(string plaintext)
    {
        // Normalize the plaintext
        string normalized = new string(plaintext.ToLower().Where(char.IsLetterOrDigit).ToArray());

        // Calculate the dimensions of the rectangle
        int length = normalized.Length;
        int c = (int)Math.Ceiling(Math.Sqrt(length));
        int r = (int)Math.Floor(Math.Sqrt(length));

        // Adjust dimensions to meet the criteria
        while (c * r < length || c < r || c - r > 1)
        {
            if (c * r < length)
            {
                r++;
            }
            else if (c < r)
            {
                c++;
            }
            else if (c - r > 1)
            {
                c++;
            }
        }

        // Create the rectangle
        char[,] rectangle = new char[r, c];
        for (int i = 0; i < length; i++)
        {
            rectangle[i / c, i % c] = normalized[i];
        }

        // Read down the columns to create the ciphertext
        StringBuilder ciphertext = new StringBuilder();
        for (int col = 0; col < c; col++)
        {
            for (int row = 0; row < r; row++)
            {
                if (rectangle[row, col] != '\0')
                {
                    ciphertext.Append(rectangle[row, col]);
                }
            }
        }

        // Split the ciphertext into chunks of length r
        string result = string.Join(" ", Enumerable.Range(0, (ciphertext.Length + r - 1) / r)
            .Select(i => ciphertext.ToString(i * r, Math.Min(r, ciphertext.Length - i * r))));

        return result;
    }
}