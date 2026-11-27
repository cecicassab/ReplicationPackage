public class SimpleCipher
{
    private string key;

    public SimpleCipher()
    {
        var random = new Random();
        key = new string(Enumerable.Repeat("abcdefghijklmnopqrstuvwxyz", 100)
          .Select(s => s[random.Next(s.Length)]).ToArray());
    }

    public SimpleCipher(string key)
    {
        this.key = key;
    }
    
    public string Key 
    {
        get
        {
            return key;
        }
    }

    public string Encode(string plaintext)
    {
        return ApplyShift(plaintext, 1);
    }

    public string Decode(string ciphertext)
    {
        return ApplyShift(ciphertext, -1);
    }

    private string ApplyShift(string text, int shift)
    {
        var result = new StringBuilder();
        var keyIndex = 0;

        foreach (var c in text)
        {
            if (char.IsLetter(c))
            {
                var lower = char.ToLower(c);
                var keyLetter = key[keyIndex];
                var keyLetterIndex = key.IndexOf(keyLetter);
                var shiftAmount = (keyLetterIndex + shift) % 26;
                var newLetterIndex = (lower - 'a' + shiftAmount) % 26;
                var newLetter = (char)('a' + newLetterIndex);
                result.Append(char.IsLower(c) ? newLetter : char.ToUpper(newLetter));
                keyIndex = (keyIndex + 1) % key.Length;
            }
            else
            {
                result.Append(c);
            }
        }

        return result.ToString();
    }
}