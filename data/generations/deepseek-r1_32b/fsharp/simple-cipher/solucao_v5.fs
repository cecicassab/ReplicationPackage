module SimpleCipher

open System

type SimpleCipher(key: string) =
    let key = if key = "" then SimpleCipher.GenerateRandomKey() else key

    static member GenerateRandomKey() = 
        let random = Random()
        let chars = Array.init 100 (fun _ -> 
            let r = random.Next(26)
            char (r + int 'a'))
        string chars

    new() = SimpleCipher("")

    member __.Key with get() = key

    member __.Encode(plaintext) = 
        let keyLength = key.Length
        plaintext
        |> Seq.mapi (fun i c ->
            let keyIndex = i % keyLength
            let keyChar = key.[keyIndex]
            let shift = int keyChar - int 'a'
            let shifted = (int c - int 'a' + shift) % 26
            char (shifted + int 'a'))
        |> Seq.toArray
        |> string

    member __.Decode(ciphertext) = 
        let keyLength = key.Length
        ciphertext
        |> Seq.mapi (fun i c ->
            let keyIndex = i % keyLength
            let keyChar = key.[keyIndex]
            let shift = int keyChar - int 'a'
            let shifted = (int c - int 'a' - shift + 26) % 26
            char (shifted + int 'a'))
        |> Seq.toArray
        |> string