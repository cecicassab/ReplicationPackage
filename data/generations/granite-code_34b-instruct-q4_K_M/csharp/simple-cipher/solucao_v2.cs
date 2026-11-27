using System;
using System.Linq;

public class SimpleCipher
{
    private string _key;
    private const string Alphabet = "abcdefghijklmnopqrstuvwxyz";

    public SimpleCipher()
    {
        _key = GenerateKey();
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
        return ApplyShift(plaintext, ShiftAmount);
    }

    public string Decode(string ciphertext)
    {
        return ApplyShift(ciphertext, x => 26 - ShiftAmount(x));
    }

    private string GenerateKey()
    {
        var random = new Random();
        return new string(
            Enumerable.Repeat(Alphabet, 100)
            .Select(s => s[random.Next(s.Length)])
            .ToArray());
    }

    private string ApplyShift(string text, Func<char, int> shiftAmount)
    {
        return new string(
            text.ToLower()
            .Select(c => Alphabet.Contains(c) ? ShiftLetter(c, shiftAmount(c)) : c)
            .ToArray());
    }

    private char ShiftLetter(char letter, int shift)
    {
        var index = Alphabet.IndexOf(letter);
        var newIndex = (index + shift) % 26;
        return Alphabet[newIndex];
    }

    private int ShiftAmount(char letter)
    {
        var index = _key.IndexOf(letter);
        return index == -1 ? 0 : index;
    }
}