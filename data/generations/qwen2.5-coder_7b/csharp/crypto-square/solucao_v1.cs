using System.Security.Cryptography;
using System.Linq;
using System.Collections.Generic;
using System.Diagnostics;
using System.Numerics;
using System;
using System.Text;

public static class CryptoSquare
{
    public static string Ciphertext(string plaintext)
    {
        // Normalize the plaintext: remove non-alphabetic characters and convert to lowercase
        string normalizedText = new string(plaintext.Where(char.IsLetterOrDigit).ToArray()).ToLower();

        // Calculate the dimensions of the rectangle
        int length = normalizedText.Length;
        int c = (int)Math.Ceiling(Math.Sqrt(length));
        int r = (int)Math.Floor(Math.Sqrt(length));

        // Ensure the rectangle dimensions satisfy the conditions
        if (r * c < length)
        {
            r++;
        }

        // Create the rectangle and fill it with the normalized text
        char[,] rectangle = new char[r, c];
        int index = 0;
        for (int i = 0; i < r; i++)
        {
            for (int j = 0; j < c; j++)
            {
                if (index < length)
                {
                    rectangle[i, j] = normalizedText[index++];
                }
                else
                {
                    rectangle[i, j] = ' ';
                }
            }
        }

        // Read down the columns to form the ciphertext
        StringBuilder ciphertext = new StringBuilder();
        for (int j = 0; j < c; j++)
        {
            for (int i = 0; i < r; i++)
            {
                ciphertext.Append(rectangle[i, j]);
            }
        }

        // Pad the last chunks with a single trailing space if necessary
        int padding = c - (ciphertext.Length % c);
        if (padding < c)
        {
            ciphertext.Append(' ', padding);
        }

        return ciphertext.ToString();
    }
}