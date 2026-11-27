using System;

public class SimpleCipher
{
    private string _key;

    public SimpleCipher()
    {
        var random = new Random();
        char[] keyArray = new char[100];
        for (int i = 0; i < 100; i++)
        {
            int shift = random.Next(26);
            keyArray[i] = (char)('a' + shift);
        }
        _key = new string(keyArray);
    }

    public SimpleCipher(string key)
    {
        if (string.IsNullOrEmpty(key))
        {
            throw new ArgumentException("Key cannot be empty.");
        }
        foreach (char c in key)
        {
            if (c < 'a' || c > 'z')
            {
                throw new ArgumentException("Key must contain only lowercase letters.");
            }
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
        if (plaintext == null)
        {
            throw new ArgumentNullException(nameof(plaintext));
        }
        char[] result = new char[plaintext.Length];
        for (int i = 0; i < plaintext.Length; i++)
        {
            char c = plaintext[i];
            if (c >= 'a' && c <= 'z')
            {
                int shift = _key[i % _key.Length] - 'a';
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
        if (ciphertext == null)
        {
            throw new ArgumentNullException(nameof(ciphertext));
        }
        char[] result = new char[ciphertext.Length];
        for (int i = 0; i < ciphertext.Length; i++)
        {
            char c = ciphertext[i];
            if (c >= 'a' && c <= 'z')
            {
                int shift = _key[i % _key.Length] - 'a';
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