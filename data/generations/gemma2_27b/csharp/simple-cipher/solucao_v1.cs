using System;
using System.Linq;
using System.Text;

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
        StringBuilder ciphertext = new StringBuilder();
        for (int i = 0; i < plaintext.Length; i++)
        {
            char plainChar = plaintext[i];
            if (char.IsLetter(plainChar))
            {
                int shift = _key[i % _key.Length] - 'a';
                char cipherChar = (char)(((plainChar - 'a' + shift) % 26) + 'a');
                ciphertext.Append(cipherChar);
            }
            else
            {
                ciphertext.Append(plainChar);
            }
        }
        return ciphertext.ToString();
    }

    public string Decode(string ciphertext)
    {
        StringBuilder plaintext = new StringBuilder();
        for (int i = 0; i < ciphertext.Length; i++)
        {
            char cipherChar = ciphertext[i];
            if (char.IsLetter(cipherChar))
            {
                int shift = _key[i % _key.Length] - 'a';
                char plainChar = (char)(((cipherChar - 'a' - shift + 26) % 26) + 'a');
                plaintext.Append(plainChar);
            }
            else
            {
                plaintext.Append(cipherChar);
            }
        }
        return plaintext.ToString();
    }
}