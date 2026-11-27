using System;
using System.Text;
using System.Collections.Generic;

public static class CryptoSquare
{
    public static string Ciphertext(string plaintext)
    {
        if (string.IsNullOrEmpty(plaintext))
        {
            return "";
        }

        // Normalize the plaintext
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

        // Compute r and c
        int r = (int)Math.Sqrt(len);
        int c;

        if (r * r >= len)
        {
            c = r;
        }
        else
        {
            c = (len + r - 1) / r; // Ceiling division
            if (c - r > 1)
            {
                r++;
                c = r;
            }
        }

        // Pad the normalized string
        int totalLength = r * c;
        string padded = normalizedStr.PadRight(totalLength, ' ');

        // Build the ciphertext
        StringBuilder ciphertextBuilder = new StringBuilder();
        for (int j = 0; j < c; j++)
        {
            for (int i = 0; i < r; i++)
            {
                int index = i * c + j;
                ciphertextBuilder.Append(padded[index]);
            }
        }
        string ciphertext = ciphertextBuilder.ToString();

        // Split into chunks
        List<string> chunks = new List<string>();
        for (int i = 0; i < ciphertext.Length; i += r)
        {
            string chunk = ciphertext.Substring(i, r);
            chunks.Add(chunk);
        }

        // Join with spaces
        return string.Join(" ", chunks);
    }
}