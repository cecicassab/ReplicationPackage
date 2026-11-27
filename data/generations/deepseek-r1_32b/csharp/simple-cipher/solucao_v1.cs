using System;
using System.Text;

public class SimpleCipher
{
    private string _key;

    public SimpleCipher()
    {
        var random = new Random();
        var keyBuilder = new StringBuilder();
        for (int i = 0; i < 100; i++)
        {
            char c = (char)('a' + random.Next(26));
            keyBuilder.Append(c);
        }
        _key = keyBuilder.ToString();
    }

    public SimpleCipher(string key)
    {
        if (string.IsNullOrEmpty(key))
        {
            throw new ArgumentException("Key cannot be null or empty.");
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
        if (string.IsNullOrEmpty(plaintext))
            return plaintext;

        var keyLength = _key.Length;
        var result = new StringBuilder();

        for (int i = 0; i < plaintext.Length; i++)
        {
            char c = plaintext[i];
            if (c >= 'a' && c <= 'z')
            {
                int keyIndex = i % keyLength;
                char keyChar = _key[keyIndex];
                int shift = keyChar - 'a';

                int encodedValue = (c - 'a' + shift) % 26;
                char encodedChar = (char)('a' + encodedValue);
                result.Append(encodedChar);
            }
            else
            {
                result.Append(c);
            }
        }

        return result.ToString();
    }

    public string Decode(string ciphertext)
    {
        if (string.IsNullOrEmpty(ciphertext))
            return ciphertext;

        var keyLength = _key.Length;
        var result = new StringBuilder();

        for (int i = 0; i < ciphertext.Length; i++)
        {
            char c = ciphertext[i];
            if (c >= 'a' && c <= 'z')
            {
                int keyIndex = i % keyLength;
                char keyChar = _key[keyIndex];
                int shift = keyChar - 'a';

                int decodedValue = (c - 'a' - shift + 26) % 26;
                char decodedChar = (char)('a' + decodedValue);
                result.Append(decodedChar);
            }
            else
            {
                result.Append(c);
            }
        }

        return result.ToString();
    }
}