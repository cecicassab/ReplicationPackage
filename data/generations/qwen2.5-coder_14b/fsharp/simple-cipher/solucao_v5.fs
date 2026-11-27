module SimpleCipher

open System.Security.Cryptography
open System.Text
open System.Linq
open System.Collections.Generic
open System.Diagnostics
open System.Numerics
open System

type SimpleCipher(key: string) =
    
    let key = 
        if String.IsNullOrEmpty(key) then
            let rng = RandomNumberGenerator.Create()
            let bytes = Array.zeroCreate 100
            rng.GetBytes(bytes)
            new string(Array.map (fun b -> char (b % 26 + int 'a')) bytes)
        else
            key.ToLower()

    member __.Key with get() = key
    
    member __.Encode(plaintext) =
        let shiftChar (c: char) (k: char) =
            if Char.IsLetter c then
                let offset = if Char.IsUpper c then int 'A' else int 'a'
                char ((int c - offset + (int k - int 'a')) % 26 + offset)
            else
                c
        plaintext.ToLower() |> Seq.zip (Seq.cycle key) |> Seq.map (fun (p, k) -> shiftChar p k) |> Seq.toArray |> String

    member __.Decode(ciphertext) =
        let shiftChar (c: char) (k: char) =
            if Char.IsLetter c then
                let offset = if Char.IsUpper c then int 'A' else int 'a'
                char ((int c - offset - (int k - int 'a') + 26) % 26 + offset)
            else
                c
        ciphertext.ToLower() |> Seq.zip (Seq.cycle key) |> Seq.map (fun (c, k) -> shiftChar c k) |> Seq.toArray |> String

    new() = SimpleCipher("")