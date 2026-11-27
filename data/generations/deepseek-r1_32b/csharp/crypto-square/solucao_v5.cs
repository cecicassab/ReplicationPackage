using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

public static class CryptoSquare
{
    public static string Ciphertext(string plaintext)
    {
        // Normalize the plaintext: remove non-letters and convert to lowercase
        string normalized = new string(plaintext.Where(c => Char.IsLetter(c))
                                                .Select(c => Char.ToLower(c))
                                                .ToArray());
        
        int len = normalized.Length;
        if (len == 0)
        {
            return "";
        }
        
        // Determine the number of rows (r) and columns (c)
        int r = (int)Math.Floor(Math.Sqrt(len));
        if (r == 0)
        {
            r = 1;
        }
        int c = (int)Math.Ceiling((double)len / r);
        
        // Adjust r and c if necessary to satisfy c - r <= 1
        if (c - r > 1)
        {
            r += 1;
            c = r;
        }
        
        // Pad the normalized string with spaces to make its length r * c
        int totalLength = r * c;
        if (normalized.Length < totalLength)
        {
            normalized += new string(' ', totalLength - normalized.Length);
        }
        
        // Build the ciphertext by reading down each column
        StringBuilder ciphertextBuilder = new StringBuilder();
        for (int j = 0; j < c; j++)
        {
            for (int i = 0; i < r; i++)
            {
                int index = i * c + j;
                ciphertextBuilder.Append(normalized[index]);
            }
        }
        string ciphertext = ciphertextBuilder.ToString();
        
        // Split the ciphertext into c chunks of r characters each
        List<string> chunks = new List<string>();
        for (int j = 0; j < c; j++)
        {
            int start = j * r;
            string chunk = ciphertext.Substring(start, r);
            chunks.Add(chunk);
        }
        
        // Join the chunks with spaces
        return string.Join(" ", chunks);
    }
}