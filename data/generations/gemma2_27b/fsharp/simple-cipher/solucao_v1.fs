module SimpleCipher

type SimpleCipher(key: string) =
    
    member __.Key with get() = key
    
    member __.Encode(plaintext) =
        let mutable ciphertext = ""
        let mutable keyIndex = 0
        for char in plaintext do
            if Char.IsLetter char then
                let shift = (int (key.[keyIndex]) - int 'a') % 26
                let base = if Char.IsUpper char then 'A' else 'a'
                let encodedChar = Char.ToUpper(char) |> (fun c -> (int c + shift - int base) % 26 + int base) |> Char.ToLower
                ciphertext <- ciphertext + string encodedChar
                keyIndex <- (keyIndex + 1) % key.Length
            else
                ciphertext <- ciphertext + string char
        ciphertext

    member __.Decode(ciphertext) =
        let mutable plaintext = ""
        let mutable keyIndex = 0
        for char in ciphertext do
            if Char.IsLetter char then
                let shift = (int (key.[keyIndex]) - int 'a') % 26
                let base = if Char.IsUpper char then 'A' else 'a'
                let decodedChar = Char.ToUpper(char) |> (fun c -> (int c - shift - int base + 26) % 26 + int base) |> Char.ToLower
                plaintext <- plaintext + string decodedChar
                keyIndex <- (keyIndex + 1) % key.Length
            else
                plaintext <- plaintext + string char
        plaintext
    
    new() = SimpleCipher(System.String.Join("", System.Array.ConvertAll(System.Security.Cryptography.RNGCryptoServiceProvider().GetBytes(100), (fun b -> (char (b % 26 + int 'a'))))))