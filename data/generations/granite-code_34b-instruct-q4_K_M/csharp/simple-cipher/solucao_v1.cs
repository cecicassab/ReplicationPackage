using System;
using System.Linq;

public class SimpleCipher
{
    private string _key;
    private const string Alphabet = "abcdefghijklmnopqrstuvwxyz";

    public SimpleCipher()
    {
        _key = GenerateRandomKey(100);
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
        return ApplyCipher(plaintext, Shift);
    }

    public string Decode(string ciphertext)
    {
        return ApplyCipher(ciphertext, Distance);
    }

    private string GenerateRandomKey(int length)
    {
        var random = new Random();
        var key = new string(
            Enumerable.Repeat(Alphabet, length)
            .Select(s => s[random.Next(s.Length)])
            .ToArray());
        return key;
    }

    private string ApplyCipher(string input, Func<int, int, int> cipher)
    {
        var output = "";
        var inputChars = input.ToLower().ToCharArray();
        var keyChars = _key.ToCharArray();

        for (int i = 0; i < input.Length; i++)
        {
            var inputCharIndex = Alphabet.IndexOf(inputChars[i]);
            if (inputCharIndex == -1)
            {
                output += inputChars[i];
                continue;
            }
            var keyCharIndex = i % keyChars.Length;
            var keyCharDistance = Alphabet.IndexOf(keyChars[keyCharIndex]);
            output += Alphabet[cipher(inputCharIndex, keyCharDistance)];
        }
        return output;
    }

    private int Shift(int inputIndex, int keyDistance)
    {
        return (inputIndex + keyDistance) % Alphabet.Length;
    }

    private int Distance(int inputIndex, int keyDistance)
    {
        return (inputIndex - keyDistance + Alphabet.Length) % Alphabet.Length;
    }
}