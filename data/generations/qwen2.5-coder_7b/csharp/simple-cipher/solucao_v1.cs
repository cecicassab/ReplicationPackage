using System;
using System.Linq;

public class SimpleCipher
{
    private string key;

    public SimpleCipher()
    {
        this.key = GenerateRandomKey(100);
    }

    public SimpleCipher(string key)
    {
        this.key = key;
    }
    
    public string Key 
    {
        get
        {
            return key;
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

    private string GenerateRandomKey(int length)
    {
        const string chars = "abcdefghijklmnopqrstuvwxyz";
        return new string(Enumerable.Repeat(chars, length)
                                  .Select(s => s[new Random().Next(s.Length)]).ToArray());
    }

    private string Transform(string input, bool isEncode)
    {
        var result = new char[input.Length];
        for (int i = 0; i < input.Length; i++)
        {
            char c = input[i];
            if (char.IsLetter(c))
            {
                char offset = char.IsUpper(c) ? 'A' : 'a';
                int shift = key[i % key.Length] - 'a';
                if (!isEncode) shift = -shift;
                result[i] = (char)(((c + shift - offset) % 26) + offset);
            }
            else
            {
                result[i] = c;
            }
        }
        return new string(result);
    }
}