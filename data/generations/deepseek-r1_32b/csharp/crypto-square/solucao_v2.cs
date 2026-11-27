using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

public static class CryptoSquare
{
    public static string Ciphertext(string plaintext)
    {
        // Normalize the input: remove non-letters and convert to lowercase
        string normalized = new string(plaintext.Where(c => Char.IsLetter(c))
                                                .Select(c => Char.ToLower(c))
                                                .ToArray());
        
        int len = normalized.Length;
        if (len == 0)
            return "";
        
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
            r += 1;
            c = r;
        }
        
        // Ensure the normalized string is of length r * c by padding with spaces if necessary
        int totalLength = r * c;
        if (normalized.Length < totalLength)
        {
            normalized += new string(' ', totalLength - normalized.Length);
        }
        
        // Build the ciphertext by reading down the columns
        StringBuilder ciphertext = new StringBuilder();
        for (int j = 0; j < c; j++)
        {
            for (int i = 0; i < r; i++)
            {
                int index = i * c + j;
                ciphertext.Append(normalized[index]);
            }
        }
        
        // Split the ciphertext into c chunks of r characters each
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