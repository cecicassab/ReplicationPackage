using System;
using System.Linq;

public class SimpleCipher
{
    private string _key;

    public SimpleCipher()
    {
        var random = new Random();
        _key = new string(Enumerable.Range(0, 100).Select(i => (char)('a' + random.Next(26))).ToArray());
    }

    public SimpleCipher(string key)
    {
        _key = key;
    }

    public string Key
    {
        get { return _key; }
    }

    public string Encode(string plaintext)
    {
        char[] result = new char[plaintext.Length];
        int keyLength = _key.Length;
        for (int i = 0; i < plaintext.Length; i++)
        {
            char c = plaintext[i];
            if (c >= 'a' && c <= 'z')
            {
                int shift = _key[i % keyLength] - 'a';
                int shifted = (c - 'a' + shift) % 26;
                result[i] = (char)('a' + shifted);
            }
            else
            {
                result[i] = c;
            }
        }
        return new string(result);
    }

    public string Decode(string ciphertext)
    {
        char[] result = new char[ciphertext.Length];
        int keyLength = _key.Length;
        for (int i = 0; i < ciphertext.Length; i++)
        {
            char c = ciphertext[i];
            if (c >= 'a' && c <= 'z')
            {
                int shift = _key[i % keyLength] - 'a';
                int shifted = (c - 'a' - shift + 26) % 26;
                result[i] = (char)('a' + shifted);
            }
            else
            {
                result[i] = c;
            }
        }
        return new string(result);
    }
}