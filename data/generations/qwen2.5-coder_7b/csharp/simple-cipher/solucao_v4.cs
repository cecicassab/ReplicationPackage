using System.Security.Cryptography;
using System.Text;
using System.Linq;
using System.Collections.Generic;
using System.Diagnostics;
using System.Numerics;
using System;
using System.Security.Cryptography;

public class SimpleCipher
{
    private string key;

    public SimpleCipher()
    {
        key = GenerateRandomKey(100);
    }

    public SimpleCipher(string key)
    {
        this.key = key.ToLower();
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
        plaintext = plaintext.ToLower();
        char[] encoded = new char[plaintext.Length];
        for (int i = 0; i < plaintext.Length; i++)
        {
            int shift = key[i % key.Length] - 'a';
            encoded[i] = (char)((plaintext[i] - 'a' + shift) % 26 + 'a');
        }
        return new string(encoded);
    }

    public string Decode(string ciphertext)
    {
        ciphertext = ciphertext.ToLower();
        char[] decoded = new char[ciphertext.Length];
        for (int i = 0; i < ciphertext.Length; i++)
        {
            int shift = key[i % key.Length] - 'a';
            decoded[i] = (char)((ciphertext[i] - 'a' - shift + 26) % 26 + 'a');
        }
        return new string(decoded);
    }

    private string GenerateRandomKey(int length)
    {
        using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
        {
            byte[] randomBytes = new byte[length];
            rng.GetBytes(randomBytes);
            StringBuilder keyBuilder = new StringBuilder(length);
            foreach (byte b in randomBytes)
            {
                keyBuilder.Append((char)('a' + b % 26));
            }
            return keyBuilder.ToString();
        }
    }
}