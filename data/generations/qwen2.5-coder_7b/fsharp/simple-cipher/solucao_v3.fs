module SimpleCipher

open System
open System.Linq

type SimpleCipher(key: string) =
    let key = if String.IsNullOrEmpty(key) then new Random().NextString(100) else key
    let keyLength = key.Length

    member __.Key with get() = key

    member __.Encode(plaintext) =
        plaintext
        |> Seq.mapi (fun i c -> 
            let shift = key.[i % keyLength] - 'a'
            char ((c - 'a' + shift) % 26 + 'a'))
        |> Seq.toArray

    member __.Decode(ciphertext) =
        ciphertext
        |> Seq.mapi (fun i c -> 
            let shift = key.[i % keyLength] - 'a'
            char ((c - 'a' - shift + 26) % 26 + 'a'))
        |> Seq.toArray

    new() = SimpleCipher("")