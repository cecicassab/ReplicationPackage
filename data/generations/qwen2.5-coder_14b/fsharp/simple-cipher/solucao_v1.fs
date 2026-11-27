module SimpleCipher

open System.Security.Cryptography
open System.Text
open System.Linq
open System.Collections.Generic
open System.Diagnostics
open System.Numerics
open System

type SimpleCipher(key: string) =
    
    member __.Key = key
    
    member __.Encode(plaintext) =
        let shiftChar (c: char) (shift: int) =
            if c >= 'a' && c <= 'z' then
                char ((int c - int 'a' + shift) % 26 + int 'a')
            else
                c
        
        let rec encodeHelper keyIndex plaintextIndex result =
            if plaintextIndex >= String.length plaintext then
                result
            else
                let shift = int (key.[keyIndex % String.length key]) - int 'a'
                let newChar = shiftChar plaintext.[plaintextIndex] shift
                encodeHelper (keyIndex + 1) (plaintextIndex + 1) (result + string newChar)
        
        encodeHelper 0 0 ""
    
    member __.Decode(ciphertext) =
        let shiftChar (c: char) (shift: int) =
            if c >= 'a' && c <= 'z' then
                char ((int c - int 'a' - shift + 26) % 26 + int 'a')
            else
                c
        
        let rec decodeHelper keyIndex ciphertextIndex result =
            if ciphertextIndex >= String.length ciphertext then
                result
            else
                let shift = int (key.[keyIndex % String.length key]) - int 'a'
                let newChar = shiftChar ciphertext.[ciphertextIndex] shift
                decodeHelper (keyIndex + 1) (ciphertextIndex + 1) (result + string newChar)
        
        decodeHelper 0 0 ""
    
    new() =
        let rng = Random()
        let key = new StringBuilder()
        for _ in 1 .. 100 do
            key.Append(char (rng.Next(int 'a', int 'z' + 1))) |> ignore
        SimpleCipher(key.ToString())