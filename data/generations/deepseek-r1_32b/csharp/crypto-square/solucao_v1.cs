using System;
using System.Text;
using System.Collections.Generic;

public static class CryptoSquare
{
    public static string Ciphertext(string plaintext)
    {
        // Normalize the input: remove non-letters and convert to lowercase
        var normalized = new StringBuilder();
        foreach (char c in plaintext)
        {
            if (char.IsLetter(c))
            {
                normalized.Append(char.ToLower(c));
            }
        }
        string normalizedStr = normalized.ToString();
        int len = normalizedStr.Length;

        if (len == 0)
        {
            return "";
        }

        // Determine the number of rows (r) and columns (c)
        int r = (int)Math.Sqrt(len);
        int c;

        if (r * r >= len)
        {
            c = r;
        }
        else if (r * (r + 1) >= len)
        {
            c = r + 1;
        }
        else
        {
            r++;
            c = r;
        }

        // Pad the normalized string to make its length equal to r * c
        int total = r * c;
        string padded = normalizedStr.PadRight(total, ' ');

        // Build the ciphertext by reading columns
        StringBuilder ciphertext = new StringBuilder();
        for (int j = 0; j < c; j++)
        {
            for (int i = 0; i < r; i++)
            {
                int index = i * c + j;
                ciphertext.Append(padded[index]);
            }
        }

        // Split the ciphertext into chunks of r characters each
        List<string> chunks = new List<string>();
        for (int i = 0; i < ciphertext.Length; i += r)
        {
            string chunk = ciphertext.ToString().Substring(i, r);
            chunks.Add(chunk);
        }

        // Join the chunks with spaces
        return string.Join(" ", chunks);
    }
}