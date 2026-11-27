module SimpleCipher

open System

type SimpleCipher(key: string) =
    
    let key = 
        key.ToCharArray()
        |> Array.map (fun c -> Char.ToLower(c))

    member __.Key with get() = String(key)
    
    member __.Encode(plaintext) = 
        let encodeLetter (letter: char) (keyLetter: char) =
            let shift = (int keyLetter - int 'a') % 26
            let lowerCasePlaintext = Char.ToLower(letter)
            let lowerCaseCiphertext = (int lowerCasePlaintext - int 'a' + shift) % 26 + int 'a'
            Char.ToString(Char.ToLower(Char(lowerCaseCiphertext)))

        plaintext.ToCharArray()
        |> Array.map (encodeLetter)
        |> String

    member __.Decode(ciphertext) = 
        let decodeLetter (letter: char) (keyLetter: char) =
            let shift = (int keyLetter - int 'a') % 26
            let lowerCaseCiphertext = Char.ToLower(letter)
            let lowerCasePlaintext = (int lowerCaseCiphertext - int 'a' - shift + 26) % 26 + int 'a'
            Char.ToString(Char.ToLower(Char(lowerCasePlaintext)))

        ciphertext.ToCharArray()
        |> Array.map (decodeLetter)
        |> String
    
    new() = SimpleCipher(RandomKey(100))

let RandomKey(length: int) =
    let rnd = Random()
    let chars = "abcdefghijklmnopqrstuvwxyz".ToCharArray()
    let key = Array.init length (fun _ -> chars.[rnd.Next(0, 26)])
    String(key)