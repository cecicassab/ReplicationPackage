module SimpleCipher

open System

type SimpleCipher(key: string) =
    
    let alphabet = "abcdefghijklmnopqrstuvwxyz"
    let key = key.ToLower()
    
    let keyStream = 
        seq { for i in 0 .. Seq.length key - 1 do
                for j in 0 .. Seq.length alphabet - 1 do
                    if alphabet.[j] = key.[i] then yield j }
    
    member __.Key with get() = key
    
    member __.Encode(plaintext) = 
        let encodeChar (char: char) =
            let index = alphabet.IndexOf(char.ToString().ToLower())
            if index = -1 then char.ToString()
            else alphabet.[(keyStream |> Seq.nth index + index) % 26].ToString()
        plaintext.ToLower()
        |> Seq.map encodeChar
        |> String.concat ""
    
    member __.Decode(ciphertext) = 
        let decodeChar (char: char) =
            let index = alphabet.IndexOf(char.ToString().ToLower())
            if index = -1 then char.ToString()
            else alphabet.[(keyStream |> Seq.nth index + 26 - index) % 26].ToString()
        ciphertext.ToLower()
        |> Seq.map decodeChar
        |> String.concat ""
    
    new() = SimpleCipher(Guid.NewGuid().ToString("n").Substring(0, 100))