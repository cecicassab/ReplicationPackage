module SimpleCipher

let private generateRandomKey() =
    let random = System.Random()
    let keyLength = 100
    let key = 
        [0..keyLength-1]
        |> List.map (fun _ -> 
            let r = random.Next(0, 26)
            char (int 'a' + r))
        |> string
    key

type SimpleCipher(key: string) =
    let key = key

    member __.Key with get() = key

    member __.Encode(plaintext: string) =
        let keyChars = key.ToCharArray()
        let keyLength = keyChars.Length
        plaintext
        |> Seq.mapi (fun i c ->
            if Char.IsLower(c) then
                let shift = keyChars[i % keyLength] - 'a'
                let shifted = (int c - int 'a' + shift) % 26
                char (shifted + int 'a')
            else
                c)
        |> string

    member __.Decode(ciphertext: string) =
        let keyChars = key.ToCharArray()
        let keyLength = keyChars.Length
        ciphertext
        |> Seq.mapi (fun i c ->
            if Char.IsLower(c) then
                let shift = keyChars[i % keyLength] - 'a'
                let shifted = (int c - int 'a' - shift + 26) % 26
                char (shifted + int 'a')
            else
                c)
        |> string

    new() = SimpleCipher(generateRandomKey())