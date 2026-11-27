module SimpleCipher

open System.Security.Cryptography
open System.Text
open System.Linq
open System.Collections.Generic
open System.Diagnostics
open System.Numerics
open System

type SimpleCipher(key: string) =
    
    let isValidKey key = key |> Seq.forall Char.IsLower
    
    let generateRandomKey length =
        let rng = RandomNumberGenerator.Create()
        let bytes = Array.zeroCreate length
        rng.GetBytes(bytes)
        bytes |> Array.map (fun b -> char (b % 26 + int 'a')) |> System.String
    
    let defaultKey = generateRandomKey 100
    
    let key = if isValidKey key then key else defaultKey
    
    let shiftChar c k =
        let offset = int 'a'
        let shifted = (int c - offset + int k - offset) % 26 + offset
        char shifted
    
    let shiftString str key =
        str
        |> Seq.mapi (fun i c -> shiftChar c key.[i % key.Length])
        |> System.String
    
    member __.Key with get() = key
    
    member __.Encode(plaintext) =
        plaintext.ToLower()
        |> Seq.filter Char.IsLetter
        |> shiftString key
        |> System.String
    
    member __.Decode(ciphertext) =
        ciphertext.ToLower()
        |> Seq.filter Char.IsLetter
        |> shiftString (key |> Seq.map (fun c -> char (26 - (int c - int 'a')))
        |> System.String
    
    new() = new SimpleCipher(defaultKey)