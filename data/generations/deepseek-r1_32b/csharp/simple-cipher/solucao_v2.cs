using System;

public class SimpleCipher
{
    private string key;

    public SimpleCipher()
    {
        var random = new Random();
        var keyChars = new char[100];
        for (int i = 0; i < 100; i++)
        {
            keyChars[i] = (char)('a' + random.Next(26));
        }
        this.key = new string(keyChars);
    }

    public SimpleCipher(string key)
    {
        if (string.IsNullOrEmpty(key))
        {
            throw new ArgumentException("Key cannot be null or empty.");
        }
        this.key = key;
    }

    public string Key
    {
        get { return this.key; }
    }

    public string Encode(string plaintext)
    {
        char[] result = new char[plaintext.Length];
        for (int i = 0; i < plaintext.Length; i++)
        {
            char c = plaintext[i];
            if (char.IsLower(c))
            {
                int keyIndex = i % this.key.Length;
                char keyChar = this.key[keyIndex];
                int shift = keyChar - 'a';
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
        for (int i = 0; i < ciphertext.Length; i++)
        {
            char c = ciphertext[i];
            if (char.IsLower(c))
            {
                int keyIndex = i % this.key.Length;
                char keyChar = this.key[keyIndex];
                int shift = keyChar - 'a';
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