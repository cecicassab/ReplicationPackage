using System;
using System.Linq;
using System.Text;

public class SimpleCipher
{
    private readonly string _key;

    public SimpleCipher()
    {
        _key = GenerateRandomKey(100);
    }

    public SimpleCipher(string key)
    {
        if (string.IsNullOrEmpty(key) || !key.All(char.IsLower))
        {
            throw new ArgumentException("Key must be a non-empty string of lowercase letters.");
        }
        _key = key;
    }
    
    public string Key 
    {
        get
        {
            return _key;
        }
    }

    public string Encode(string plaintext)
    {
        return Transform(plaintext, (p, k) => (p - 'a' + k - 'a') % 26 + 'a');
    }

    public string Decode(string ciphertext)
    {
        return Transform(ciphertext, (c, k) => (c - 'a' - (k - 'a') + 26) % 26 + 'a');
    }

    private string Transform(string text, Func<char, char, char> transformFunc)
    {
        StringBuilder result = new StringBuilder();
        for (int i = 0; i < text.Length; i++)
        {
            char transformedChar = transformFunc(text[i], _key[i % _key.Length]);
            result.Append(transformedChar);
        }
        return result.ToString();
    }

    private string GenerateRandomKey(int length)
    {
        Random random = new Random();
        const string chars = "abcdefghijklmnopqrstuvwxyz";
        return new string(Enumerable.Repeat(chars, length)
            .Select(s => s[random.Next(s.Length)]).ToArray());
    }
}