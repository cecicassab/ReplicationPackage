using System;
using System.Text;
using System.Linq;

public static class CryptoSquare
{
    public static string Ciphertext(string plaintext)
    {
        // Normalize the input
        plaintext = new string(plaintext.ToLower().Where(char.IsLetterOrDigit).ToArray());

        int length = plaintext.Length;
        int c = (int)Math.Ceiling(Math.Sqrt(length));
        int r = (int)Math.Floor(Math.Sqrt(length));

        // Adjust c and r to meet the conditions
        while (c * r < length || c < r || c - r > 1)
        {
            if (c * r < length)
            {
                c++;
            }
            else if (c < r)
            {
                c++;
            }
            else if (c - r > 1)
            {
                r++;
            }
        }

        // Create the rectangle
        char[,] rectangle = new char[r, c];
        for (int i = 0; i < length; i++)
        {
            rectangle[i / c, i % c] = plaintext[i];
        }

        // Read down the columns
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

        // Add spaces to chunks
        StringBuilder result = new StringBuilder();
        for (int i = 0; i < ciphertext.Length; i += r)
        {
            result.Append(ciphertext.Substring(i, Math.Min(r, ciphertext.Length - i)).PadRight(r, ' '));
            if (i + r < ciphertext.Length)
            {
                result.Append(' ');
            }
        }

        return result.ToString();
    }
}