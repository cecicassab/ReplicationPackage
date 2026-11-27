module SimpleCipher

open System.Security.Cryptography
open System.Text
open System.Linq
open System.Collections.Generic
open System.Diagnostics
open System.Numerics
open System

type SimpleCipher(key: string) =
    
    member __.Key with get() = key
    
    member __.Encode(plaintext) =
        let shiftChar c k =
            let baseChar = 'a'
            let shift = (int k - int baseChar)
            let newChar = char ((int c - int baseChar + shift) % 26 + int baseChar)
            newChar
        
        let rec encodeHelper plaintext key index =
            match plaintext with
            | [] -> []
            | h::t ->
                let keyChar = key.[index % key.Length]
                let shiftedChar = shiftChar h keyChar
                shiftedChar :: encodeHelper t key (index + 1)
        
        let plaintextChars = plaintext.ToCharArray() |> Array.toList
        let encodedChars = encodeHelper plaintextChars key 0
        new string(encodedChars |> List.toArray)
    
    member __.Decode(ciphertext) =
        let shiftChar c k =
            let baseChar = 'a'
            let shift = (int k - int baseChar)
            let newChar = char ((int c - int baseChar - shift + 26) % 26 + int baseChar)
            newChar
        
        let rec decodeHelper ciphertext key index =
            match ciphertext with
            | [] -> []
            | h::t ->
                let keyChar = key.[index % key.Length]
                let shiftedChar = shiftChar h keyChar
                shiftedChar :: decodeHelper t key (index + 1)
        
        let ciphertextChars = ciphertext.ToCharArray() |> Array.toList
        let decodedChars = decodeHelper ciphertextChars key 0
        new string(decodedChars |> List.toArray)
    
    new() =
        let rng = Random()
        let key = [| for _ in 1 .. 100 -> char (rng.Next(int 'a', int 'z' + 1)) |]
        SimpleCipher(new string(key))