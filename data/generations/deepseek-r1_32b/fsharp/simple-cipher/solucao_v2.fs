module SimpleCipher

open System

type SimpleCipher(key: string) =
    let key =
        if String.IsNullOrEmpty(key) then
            let random = Random()
            let chars = [for _ in 1..100 do yield char (random.Next(26) + int 'a')]
            new string(chars |> Array.ofList)
        else
            key.ToLower()

    member __.Key with get() = key

    member __.Encode(plaintext: string) =
        let keyLength = __.Key.Length
        plaintext
        |> Seq.mapi (fun i c ->
            let keyIndex = i % keyLength
            let keyChar = __.Key[keyIndex]
            let shift = keyChar - 'a'
            if Char.IsLower c then
                let cValue = int c
                let shifted = (cValue - int 'a' + shift) % 26
                char (int 'a' + shifted)
            elif Char.IsUpper c then
                let cValue = int c
                let shifted = (cValue - int 'A' + shift) % 26
                char (int 'A' + shifted)
            else
                c
        )
        |> string

    member __.Decode(ciphertext: string) =
        let keyLength = __.Key.Length
        ciphertext
        |> Seq.mapi (fun i c ->
            let keyIndex = i % keyLength
            let keyChar = __.Key[keyIndex]
            let shift = keyChar - 'a'
            if Char.IsLower c then
                let cValue = int c
                let shifted = (cValue - int 'a' - shift + 26) % 26
                char (int 'a' + shifted)
            elif Char.IsUpper c then
                let cValue = int c
                let shifted = (cValue - int 'A' - shift + 26) % 26
                char (int 'A' + shifted)
            else
                c
        )
        |> string

    new() = SimpleCipher("")