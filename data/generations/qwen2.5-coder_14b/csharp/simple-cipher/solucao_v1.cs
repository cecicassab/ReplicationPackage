using System;
using System.Linq;
using System.Security.Cryptography;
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
        return Transform(plaintext, true);
    }

    public string Decode(string ciphertext)
    {
        return Transform(ciphertext, false);
    }

    private string Transform(string text, bool encode)
    {
        var result = new StringBuilder();
        for (int i = 0; i < text.Length; i++)
        {
            char letter = text[i];
            if (char.IsLetter(letter))
            {
                char baseChar = char.IsUpper(letter) ? 'A' : 'a';
                int shift = _key[i % _key.Length] - 'a';
                if (!encode)
                {
                    shift = -shift;
                }
                char shiftedLetter = (char)(((letter + shift - baseChar) % 26) + baseChar);
                result.Append(shiftedLetter);
            }
            else
            {
                result.Append(letter);
            }
        }
        return result.ToString();
    }

    private string GenerateRandomKey(int length)
    {
        using (var rng = new RNGCryptoServiceProvider())
        {
            var bytes = new byte[length];
            rng.GetBytes(bytes);
            return new string(bytes.Select(b => (char)('a' + b % 26)).ToArray());
        }
    }
}