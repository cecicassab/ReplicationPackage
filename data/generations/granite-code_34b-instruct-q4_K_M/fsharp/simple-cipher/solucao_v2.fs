fsharp

module SimpleCipher

open System

type SimpleCipher(key: string) =
    
    let key = 
        let key = key.ToLower()
        if key.Length < 100 then
            let rnd = Random()
            let chars = "abcdefghijklmnopqrstuvwxyz"
            let key = String.init 100 (fun _ -> chars.[rnd.Next(26)])
            key
        else key

    member __.Key with get() = key
    
    member __.Encode(plaintext) = 
        let encode (c: char) (k: char) =
            let a = int c - int 'a'
            let b = int k - int 'a'
            let c = (a + b) % 26
            char (int 'a' + c)
        let encodeAll (p: string) =
            p.ToLower()
            |> Seq.zip key
            |> Seq.map (fun (c, k) -> encode c k)
            |> String
        encodeAll plaintext

    member __.Decode(ciphertext) = 
        let decode (c: char) (k: char) =
            let a = int c - int 'a'
            let b = int k - int 'a'
            let c = (a - b + 26) % 26
            char (int 'a' + c)
        let decodeAll (c: string) =
            c.ToLower()
            |> Seq.zip key
            |> Seq.map (fun (c, k) -> decode c k)
            |> String
        decodeAll ciphertext

    new() = SimpleCipher(String.init 100 (fun _ -> "abcdefghijklmnopqrstuvwxyz".[Random().Next(26)]))