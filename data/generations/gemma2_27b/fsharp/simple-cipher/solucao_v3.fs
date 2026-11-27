module SimpleCipher

type SimpleCipher(key: string) =
    
    member __.Key with get() = key
    
    member __.Encode(plaintext) =
        let mutable ciphertext = ""
        let mutable keyIndex = 0
        for char in plaintext do
            if charalpha char then
                let shift = (int (key.[keyIndex]) - int 'a') % 26
                let newChar = char |> tolower |> (fun c -> (int c + shift - int 'a') % 26 + int 'a' |> char)
                ciphertext <- ciphertext + newChar
                keyIndex <- (keyIndex + 1) % key.Length
            else
                ciphertext <- ciphertext + char
        ciphertext

    member __.Decode(ciphertext) =
        let mutable plaintext = ""
        let mutable keyIndex = 0
        for char in ciphertext do
            if charalpha char then
                let shift = (int (key.[keyIndex]) - int 'a') % 26
                let newChar = char |> tolower |> (fun c -> (int c - shift - int 'a') % 26 + int 'a' |> char)
                plaintext <- plaintext + newChar
                keyIndex <- (keyIndex + 1) % key.Length
            else
                plaintext <- plaintext + char
        plaintext
    
    new() = SimpleCipher(System.String.Join("", System.Array.ConvertAll(System.Array.CreateInstance(typeof<char>, 100), (fun _ -> (char)(int 'a' + (System.Random().Next(26)))))))