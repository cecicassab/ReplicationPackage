using System;
using System.Linq;

public class SimpleCipher
{
    private string _key;

    public SimpleCipher()
    {
        _key = RandomKey(100);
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
        return ApplyShift(plaintext, true);
    }

    public string Decode(string ciphertext)
    {
        return ApplyShift(ciphertext, false);
    }

    private string ApplyShift(string text, bool encode)
    {
        var key = _key.ToCharArray();
        var textChars = text.ToCharArray();
        var result = new char[text.Length];

        for (int i = 0; i < text.Length; i++)
        {
            var keyIndex = i % key.Length;
            var shift = key[keyIndex] - 'a';
            var textChar = textChars[i];
            var textCharIndex = textChar - 'a';

            if (char.IsLower(textChar))
            {
                var resultCharIndex = encode ? (textCharIndex + shift) % 26 : (textCharIndex - shift + 26) % 26;
                result[i] = (char)('a' + resultCharIndex);
            }
            else
            {
                result[i] = textChar;
            }
        }

        return new string(result);
    }

    private static string RandomKey(int length)
    {
        const string chars = "abcdefghijklmnopqrstuvwxyz";
        var random = new Random();
        return new string(
            Enumerable.Repeat(chars, length)
              .Select(s => s[random.Next(s.Length)])
              .ToArray());
    }
}