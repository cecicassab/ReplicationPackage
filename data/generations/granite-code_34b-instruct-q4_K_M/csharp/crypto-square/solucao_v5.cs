public static class CryptoSquare
{
    public static string Ciphertext(string plaintext)
    {
        var normalized = plaintext.Replace(" ", "").Replace(",", "").Replace(".", "").ToLower();
        var size = (int)Math.Ceiling(Math.Sqrt(normalized.Length));
        var rows = (int)Math.Ceiling((double)normalized.Length / size);
        var ciphertext = new StringBuilder();

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < size; j++)
            {
                var index = i + j * rows;
                if (index < normalized.Length)
                {
                    ciphertext.Append(normalized[index]);
                }
            }
            ciphertext.Append(" ");
        }

        return ciphertext.ToString().TrimEnd();
    }
}