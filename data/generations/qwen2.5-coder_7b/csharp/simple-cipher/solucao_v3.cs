using System;
using System.Linq;

public class SimpleCipher
{
    private string key;

    public SimpleCipher()
    {
        key = GenerateRandomKey(100);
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

    private string Transform(string input, bool isEncoding)
    {
        char[] result = new char[input.Length];
        for (int i = 0; i < input.Length; i++)
        {
            char c = input[i];
            if (char.IsLetter(c))
            {
                char baseChar = char.IsUpper(c) ? 'A' : 'a';
                int shift = key[i % key.Length] - 'a';
                int offset = isEncoding ? shift : -shift;
                result[i] = (char)(((c - baseChar + offset + 26) % 26) + baseChar);
            }
            else
            {
                result[i] = c;
            }
        }
        return new string(result);
    }

    private string GenerateRandomKey(int length)
    {
        const string chars = "abcdefghijklmnopqrstuvwxyz";
        return new string(Enumerable.Repeat(chars, length)
                                  .Select(s => s[new Random().Next(s.Length)]).ToArray());
    }
}