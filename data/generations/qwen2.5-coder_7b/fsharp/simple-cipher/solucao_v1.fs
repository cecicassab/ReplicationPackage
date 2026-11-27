open System
open System.Linq

module SimpleCipher

type SimpleCipher(key: string) =
    
    let generateRandomKey(length: int) =
        let chars = "abcdefghijklmnopqrstuvwxyz"
        new string(Enumerable.Repeat(chars, length) |> Seq.Flatten |> Seq.Randomize |> Seq.Take(length) |> Seq.toArray)
    
    let shiftChar(c: char, shift: int) =
        if c >= 'a' && c <= 'z' then
            let offset = int c - int 'a'
            let shifted = (offset + shift) % 26
            char (int 'a' + shifted)
        else
            c
    
    let encodeChar(c: char, keyChar: char) =
        shiftChar(c, int keyChar - int 'a')
    
    let decodeChar(c: char, keyChar: char) =
        shiftChar(c, 26 - (int keyChar - int 'a'))
    
    member __.Key with get() = key
    
    member __.Encode(plaintext) =
        let key = if String.IsNullOrEmpty(key) then generateRandomKey(100) else key
        let keyChars = key.ToCharArray()
        let keyLength = keyChars.Length
        plaintext.ToCharArray()
        |> Array.mapi (fun i c -> encodeChar(c, keyChars.[i % keyLength]))
        |> new string
    
    member __.Decode(ciphertext) =
        let key = if String.IsNullOrEmpty(key) then generateRandomKey(100) else key
        let keyChars = key.ToCharArray()
        let keyLength = keyChars.Length
        ciphertext.ToCharArray()
        |> Array.mapi (fun i c -> decodeChar(c, keyChars.[i % keyLength]))
        |> new string
    
    new() = SimpleCipher(generateRandomKey(100))