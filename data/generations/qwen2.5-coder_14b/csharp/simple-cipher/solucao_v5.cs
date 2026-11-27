using System;
using System.Linq;

public class SimpleCipher
{
    private readonly string _key;

    public SimpleCipher()
    {
        _key = new string(Enumerable.Range(0, 100)
                                     .Select(_ => (char)('a' + new Random().Next(0, 26)))
                                     .ToArray());
    }

    public SimpleCipher(string key)
    {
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
        return Transform(plaintext, (c, shift) => (char)((c - 'a' + shift) % 26 + 'a'));
    }

    public string Decode(string ciphertext)
    {
        return Transform(ciphertext, (c, shift) => (char)((c - 'a' - shift + 26) % 26 + 'a'));
    }

    private string Transform(string text, Func<char, int, char> transformFunc)
    {
        return new string(Enumerable.Range(0, text.Length)
                                     .Select(i => transformFunc(text[i], _key[i % _key.Length] - 'a'))
                                     .ToArray());
    }
}