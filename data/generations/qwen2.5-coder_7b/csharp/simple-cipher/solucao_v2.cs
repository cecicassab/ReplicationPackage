using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

public class SimpleCipher
{
    private string key;

    public SimpleCipher()
    {
        key = GenerateRandomKey(100);
    }

    public SimpleCipher(string key)
    {
        this.key = key.ToLower();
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
        return Transform(plaintext, true);
    }

    public string Decode(string ciphertext)
    {
        return Transform(ciphertext, false);
    }

    private string Transform(string input, bool isEncode)
    {
        StringBuilder result = new StringBuilder();
        int keyLength = key.Length;
        int keyIndex = 0;

        foreach (char c in input)
        {
            if (char.IsLetter(c))
            {
                char offset = char.IsUpper(c) ? 'A' : 'a';
                int shift = isEncode ? key[keyIndex] - 'a' : 'a' - key[keyIndex];
                char transformedChar = (char)(((c + shift - offset) % 26) + offset);
                result.Append(transformedChar);
                keyIndex = (keyIndex + 1) % keyLength;
            }
            else
            {
                result.Append(c);
            }
        }

        return result.ToString();
    }

    private string GenerateRandomKey(int length)
    {
        using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
        {
            byte[] randomBytes = new byte[length];
            rng.GetBytes(randomBytes);
            return Encoding.ASCII.GetString(randomBytes)
                .Where(char.IsLetter)
                .Select(c => char.ToLower(c))
                .Take(length)
                .Aggregate((current, next) => current + next);
        }
    }
}