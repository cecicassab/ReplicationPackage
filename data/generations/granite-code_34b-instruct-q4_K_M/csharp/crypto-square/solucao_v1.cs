using System;
using System.Linq;

public static class CryptoSquare
{
    public static string Ciphertext(string plaintext)
    {
        if (string.IsNullOrEmpty(plaintext))
            return "";

        var normalizedPlaintext = plaintext.ToLower()
            .Where(c => char.IsLetter(c))
            .ToArray();

        var columns = (int)Math.Ceiling(Math.Sqrt(normalizedPlaintext.Length));
        var rows = (int)Math.Ceiling((double)normalizedPlaintext.Length / columns);

        var ciphertext = new string[rows];

        for (int i = 0; i < rows; i++)
        {
            ciphertext[i] = new string(normalizedPlaintext
                .Skip(i * columns)
                .Take(columns)
                .ToArray());
        }

        return string.Join(" ", ciphertext);
    }
}