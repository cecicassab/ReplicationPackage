using System;
using System.Linq;

public static class CryptoSquare
{
    public static string Ciphertext(string plaintext)
    {
        var normalizedPlaintext = plaintext.Replace(" ", "")
            .Replace(",", "")
            .Replace(".", "")
            .ToLower();

        var messageLength = normalizedPlaintext.Length;
        var columns = (int)Math.Ceiling(Math.Sqrt(messageLength));
        var rows = (int)Math.Ceiling((double)messageLength / columns);

        var ciphertext = normalizedPlaintext
            .Select((c, i) => new { c, i })
            .GroupBy(x => x.i / rows)
            .Select(g => new string(g.Select(x => x.c).ToArray()))
            .Aggregate((x, y) => x + " " + y);

        return ciphertext;
    }
}