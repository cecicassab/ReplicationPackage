module SimpleCipher

type SimpleCipher(key: string) =
    
    member __.Key with get() = key

    member __.Encode(plaintext) =
        let mutable encoded = ""
        let mutable keyIndex = 0
        for char in plaintext do
            if charalpha char then
                let shift = (int (key.[keyIndex]) - (int 'a')) % 26
                let shiftedChar = 
                    if char >= 'a' && char <= 'z' then
                        char |> (fun c -> (int c + shift - int 'a') % 26 + int 'a') |> char
                    else
                        char |> (fun c -> (int c + shift - int 'A') % 26 + int 'A') |> char
                encoded <- encoded + string shiftedChar
                keyIndex <- (keyIndex + 1) % key.Length
            else
                encoded <- encoded + string char
        encoded

    member __.Decode(ciphertext) =
        let mutable decoded = ""
        let mutable keyIndex = 0
        for char in ciphertext do
            if charalpha char then
                let shift = (int (key.[keyIndex]) - (int 'a')) % 26
                let shiftedChar = 
                    if char >= 'a' && char <= 'z' then
                        char |> (fun c -> (int c - shift - int 'a' + 26) % 26 + int 'a') |> char
                    else
                        char |> (fun c -> (int c - shift - int 'A' + 26) % 26 + int 'A') |> char
                decoded <- decoded + string shiftedChar
                keyIndex <- (keyIndex + 1) % key.Length
            else
                decoded <- decoded + string char
        decoded

    new() = SimpleCipher(System.String.Join("", System.Array.init 100 (fun _ -> (char) (int 'a' + (System.Random().Next(26))))) )