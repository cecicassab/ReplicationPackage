using System;

public class SimpleCipher
{
    private string key;

    public SimpleCipher()
    {
        Random random = new Random();
        char[] keyArray = new char[100];
        for (int i = 0; i < 100; i++)
        {
            keyArray[i] = (char)('a' + random.Next(26));
        }
        this.key = new string(keyArray);
    }

    public SimpleCipher(string key)
    {
        this.key = key;
    }

    public string Key
    {
        get
        {
            return this.key;
        }
    }

    public string Encode(string plaintext)
    {
        char[] ciphertext = new char[plaintext.Length];
        for (int i = 0; i < plaintext.Length; i++)
        {
            char c = plaintext[i];
            if (char.IsLetter(c))
            {
                int keyIndex = i % this.key.Length;
                char keyChar = this.key[keyIndex];
                int shift = keyChar - 'a';
                bool isUpper = char.IsUpper(c);
                int baseValue = isUpper ? 'A' : 'a';
                int cValue = c - baseValue;
                int shifted = (cValue + shift) % 26;
                if (shifted < 0)
                {
                    shifted += 26;
                }
                ciphertext[i] = (char)(baseValue + shifted);
            }
            else
            {
                ciphertext[i] = c;
            }
        }
        return new string(ciphertext);
    }

    public string Decode(string ciphertext)
    {
        char[] plaintext = new char[ciphertext.Length];
        for (int i = 0; i < ciphertext.Length; i++)
        {
            char c = ciphertext[i];
            if (char.IsLetter(c))
            {
                int keyIndex = i % this.key.Length;
                char keyChar = this.key[keyIndex];
                int shift = keyChar - 'a';
                bool isUpper = char.IsUpper(c);
                int baseValue = isUpper ? 'A' : 'a';
                int cValue = c - baseValue;
                int shifted = (cValue - shift) % 26;
                if (shifted < 0)
                {
                    shifted += 26;
                }
                plaintext[i] = (char)(baseValue + shifted);
            }
            else
            {
                plaintext[i] = c;
            }
        }
        return new string(plaintext);
    }
}