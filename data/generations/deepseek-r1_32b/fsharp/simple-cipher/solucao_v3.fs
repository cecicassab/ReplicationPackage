module SimpleCipher

open System

type SimpleCipher(key: string) =
    let _key =
        if key.Length = 0 then
            let random = Random()
            let keyLength = 100
            [for _ in 1..keyLength do
                let c = random.Next(26)
                yield (char)(c + int 'a')]
            |> string
        else
            key

    member __.Key with get() = _key

    member __.Encode(plaintext) =
        let key = __.Key
        let keyLength = key.Length
        plaintext
        |> Seq.mapi (fun i c ->
            if c >= 'a' && c <= 'z' then
                let shift = key.[i % keyLength] - 'a'
                let shifted = (int c - int 'a' + shift) % 26
                char (shifted + int 'a')
            else
                c)
        |> string

    member __.Decode(ciphertext) =
        let key = __.Key
        let keyLength = key.Length
        ciphertext
        |> Seq.mapi (fun i c ->
            if c >= 'a' && c <= 'z' then
                let shift = key.[i % keyLength] - 'a'
                let shifted = (int c - int 'a' - shift + 26) % 26
                char (shifted + int 'a')
            else
                c)
        |> string

    new() =
        let random = Random()
        let keyLength = 100
        let key =
            [for _ in 1..keyLength do
                let c = random.Next(26)
                yield (char)(c + int 'a')]
            |> string
        SimpleCipher(key)