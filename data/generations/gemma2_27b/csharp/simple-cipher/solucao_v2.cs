using System;
using System.Linq;

public class SimpleCipher
{
    private string _key;

    public SimpleCipher()
    {
        Random random = new Random();
        _key = new string(Enumerable.Range(0, 100).Select(i => (char)('a' + random.Next(26))).ToArray());
    }

    public SimpleCipher(string key)
    {
        _key = key.ToLower();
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
        return Transform(plaintext, (a, b) => (char)((a + b - 'a') % 26 + 'a'));
    }

    public string Decode(string ciphertext)
    {
        return Transform(ciphertext, (a, b) => (char)((a - b + 26) % 26 + 'a'));
    }

    private string Transform(string text, Func<char, char, char> transformFunc)
    {
        string result = "";
        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];
            if (char.IsLetter(c))
            {
                int shift = _key[i % _key.Length] - 'a';
                result += transformFunc(c, (char)shift);
            }
            else
            {
                result += c;
            }
        }
        return result;
    }
}