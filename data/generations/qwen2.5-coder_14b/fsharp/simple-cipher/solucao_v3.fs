module SimpleCipher

open System.Security.Cryptography
open System.Text
open System.Linq
open System.Collections.Generic
open System.Diagnostics
open System.Numerics
open System

type SimpleCipher(key: string) =
    
    let generateRandomKey length =
        let chars = "abcdefghijklmnopqrstuvwxyz"
        let rng = Random()
        new string(Array.init length (fun _ -> chars.[rng.Next(chars.Length)]))
    
    let normalizeKey key =
        if String.IsNullOrEmpty(key) then
            generateRandomKey 100
        else
            key.ToLower()
    
    let shiftChar (keyChar: char) (plainChar: char) =
        let keyShift = keyChar - 'a'
        let shiftedChar = char(((int plainChar - int 'a' + keyShift) % 26) + int 'a')
        shiftedChar
    
    let unshiftChar (keyChar: char) (cipherChar: char) =
        let keyShift = keyChar - 'a'
        let unshiftedChar = char(((int cipherChar - int 'a' - keyShift + 26) % 26) + int 'a')
        unshiftedChar
    
    member __.Key with get() = key
    
    member __.Encode(plaintext) =
        let normalizedKey = normalizeKey key
        let rec encodeHelper keyIndex plaintext =
            match plaintext with
            | [] -> []
            | h::t ->
                let keyChar = normalizedKey.[keyIndex % normalizedKey.Length]
                let shiftedChar = shiftChar keyChar h
                shiftedChar :: encodeHelper (keyIndex + 1) t
        new string(encodeHelper 0 (Seq.toList plaintext))
    
    member __.Decode(ciphertext) =
        let normalizedKey = normalizeKey key
        let rec decodeHelper keyIndex ciphertext =
            match ciphertext with
            | [] -> []
            | h::t ->
                let keyChar = normalizedKey.[keyIndex % normalizedKey.Length]
                let unshiftedChar = unshiftChar keyChar h
                unshiftedChar :: decodeHelper (keyIndex + 1) t
        new string(decodeHelper 0 (Seq.toList ciphertext))
    
    new() = new SimpleCipher(generateRandomKey 100)