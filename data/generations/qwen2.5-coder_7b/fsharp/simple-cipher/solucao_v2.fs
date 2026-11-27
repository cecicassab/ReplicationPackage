open System
open System.Linq

module SimpleCipher

type SimpleCipher(key: string) =
    
    member __.Key with get() = key
    
    member __.Encode(plaintext) =
        let shift (c: char) (k: char) =
            let baseChar = if Char.IsUpper(c) then 'A' else 'a'
            let shiftAmount = (int k - int baseChar) % 26
            char ((int c - int baseChar + shiftAmount) % 26 + int baseChar)
        plaintext |> Seq.mapi (fun i c -> shift c key.[i % key.Length]) |> Seq.toArray |> string
    
    member __.Decode(ciphertext) =
        let shift (c: char) (k: char) =
            let baseChar = if Char.IsUpper(c) then 'A' else 'a'
            let shiftAmount = (int k - int baseChar) % 26
            char ((int c - int baseChar - shiftAmount + 26) % 26 + int baseChar)
        ciphertext |> Seq.mapi (fun i c -> shift c key.[i % key.Length]) |> Seq.toArray |> string
    
    new() =
        let random = new Random()
        let randomKey = new string(Enumerable.Repeat('a', 100).Select(fun _ -> 'a' + random.Next(26)).ToArray())
        SimpleCipher(randomKey)