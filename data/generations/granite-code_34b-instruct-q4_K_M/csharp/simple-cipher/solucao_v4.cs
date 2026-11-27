using System;
using System.Linq;

public class SimpleCipher
{
    private string _key;

    public SimpleCipher()
    {
        _key = GenerateRandomKey();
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
        return ApplyCipher(plaintext, Shift);
    }

    public string Decode(string ciphertext)
    {
        return ApplyCipher(ciphertext, ShiftBack);
    }

    private string GenerateRandomKey()
    {
        const string chars = "abcdefghijklmnopqrstuvwxyz";
        var random = new Random();
        return new string(
            Enumerable.Repeat(chars, 100)
            .Select(s => s[random.Next(s.Length)])
            .ToArray());
    }

    private string ApplyCipher(string text, Func<char, int, char> cipher)
    {
        var result = "";
        var keyIndex = 0;

        foreach (var c in text)
        {
            if (char.IsLetter(c))
            {
                result += cipher(c, GetKeyOffset(keyIndex));
                keyIndex = (keyIndex + 1) % _key.Length;
            }
            else
            {
                result += c;
            }
        }

        return result;
    }

    private int GetKeyOffset(int index)
    {
        return _key[index % _key.Length] - 'a';
    }

    private char Shift(char c, int shift)
    {
        var baseChar = char.IsLower(c) ? 'a' : 'A';
        var charIndex = c - baseChar;
        var shiftedIndex = (charIndex + shift) % 26;
        return (char)(shiftedIndex + baseChar);
    }

    private char ShiftBack(char c, int shift)
    {
        return Shift(c, 26 - shift);
    }
}