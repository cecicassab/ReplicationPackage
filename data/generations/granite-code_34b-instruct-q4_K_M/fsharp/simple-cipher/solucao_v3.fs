module SimpleCipher

open System

type SimpleCipher(key: string) =
    
    let key = 
        let key = key.ToLower()
        if key = "" then
            let rnd = Random()
            String.init 100 (fun _ -> char (rnd.Next('a', 'z' + 1)))
        else
            key

    let alphabet = "abcdefghijklmnopqrstuvwxyz"

    let shiftDistance (letter: char) =
        alphabet.IndexOf(letter)

    let shift (letter: char) (distance: int) =
        let index = (shiftDistance letter + distance) % alphabet.Length
        alphabet.[index]

    let encode' (plaintext: string) =
        plaintext
        |> Seq.mapi (fun i c ->
            if alphabet.Contains(c) then
                shift c (shiftDistance key.[i % key.Length])
            else
                c)
        |> String

    let decode' (ciphertext: string) =
        ciphertext
        |> Seq.mapi (fun i c ->
            if alphabet.Contains(c) then
                shift c (-shiftDistance key.[i % key.Length])
            else
                c)
        |> String

    member __.Key with get() = key
    
    member __.Encode(plaintext) = encode' plaintext
    
    member __.Decode(ciphertext) = decode' ciphertext
    
    new() = SimpleCipher ""