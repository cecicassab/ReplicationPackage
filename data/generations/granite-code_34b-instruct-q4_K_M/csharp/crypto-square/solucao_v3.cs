public static class CryptoSquare
{
    public static string Ciphertext(string plaintext)
    {
        var normalizedPlaintext = plaintext
            .Replace(" ", "")
            .Replace(",", "")
            .Replace(".", "")
            .ToLower();

        var side = (int)Math.Ceiling(Math.Sqrt(normalizedPlaintext.Length));
        var ciphertext = new StringBuilder();

        for (var column = 0; column < side; column++)
        {
            for (var row = 0; row < side; row++)
            {
                var index = column * side + row;
                if (index < normalizedPlaintext.Length)
                {
                    ciphertext.Append(normalizedPlaintext[index]);
                }
            }

            ciphertext.Append(' ');
        }

        return ciphertext.ToString().TrimEnd();
    }
}