using System;
using System.Linq;
using System.Text;

public class SimpleCipher
{
    private string _key;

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
        return ShiftText(plaintext, true);
    }

    public string Decode(string ciphertext)
    {
        return ShiftText(ciphertext, false);
    }

    private string ShiftText(string text, bool encode)
    {
        StringBuilder result = new StringBuilder();
        for (int i = 0; i < text.Length; i++)
        {
            char letter = text[i];
            char keyChar = _key[i % _key.Length];
            int shift = keyChar - 'a';
            if (!encode)
            {
                shift = 26 - shift;
            }
            char shiftedLetter = (char)((letter - 'a' + shift) % 26 + 'a');
            result.Append(shiftedLetter);
        }
        return result.ToString();
    }

    private string GenerateRandomKey(int length)
    {
        Random random = new Random();
        const string chars = "abcdefghijklmnopqrstuvwxyz";
        return new string(Enumerable.Repeat(chars, length)
            .Select(s => s[random.Next(s.Length)]).ToArray());
    }
}