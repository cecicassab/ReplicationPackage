module SimpleCipher

type SimpleCipher(key: string) =
    
    member __.Key with get() = key
    
    member __.Encode(plaintext) =
        let mutable ciphertext = ""
        let mutable keyIndex = 0
        for char in plaintext do
            if charalpha char then
                let shift = (int (key.[keyIndex]) - int 'a') % 26
                let newChar = 
                    if char >= 'a' && char <= 'z' then
                        char |> (fun c -> (int c + shift - int 'a') % 26 + int 'a' |> char)
                    else
                        char |> (fun c -> (int c + shift - int 'A') % 26 + int 'A' |> char)
                ciphertext <- ciphertext + string newChar
                keyIndex <- (keyIndex + 1) % key.Length
            else
                ciphertext <- ciphertext + string char
        ciphertext

    member __.Decode(ciphertext) =
        let mutable plaintext = ""
        let mutable keyIndex = 0
        for char in ciphertext do
            if charalpha char then
                let shift = (int (key.[keyIndex]) - int 'a') % 26
                let newChar = 
                    if char >= 'a' && char <= 'z' then
                        char |> (fun c -> (int c - shift - int 'a' + 26) % 26 + int 'a' |> char)
                    else
                        char |> (fun c -> (int c - shift - int 'A' + 26) % 26 + int 'A' |> char)
                plaintext <- plaintext + string newChar
                keyIndex <- (keyIndex + 1) % key.Length
            else
                plaintext <- plaintext + string char
        plaintext

    new() = SimpleCipher(System.String.Concat(
        [for _ in 1..100 -> System.Char.ToLower((char) (int 'a' + (System.Random().Next(26))))]
    ))