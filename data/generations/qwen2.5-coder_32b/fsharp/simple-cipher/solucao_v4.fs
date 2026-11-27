module SimpleCipher

type SimpleCipher(key: string) =
    
    let alphabet = "abcdefghijklmnopqrstuvwxyz"
    let keyLength = key.Length
    let keyShifts = key |> Seq.map (fun c -> int c - int 'a') |> Seq.toArray

    member __.Key with get() = key
    
    member __.Encode(plaintext) = 
        plaintext 
        |> Seq.mapi (fun i c -> 
            let shift = keyShifts.[i % keyLength]
            let index = (int c - int 'a' + shift) % 26
            alphabet.[index])
        |> System.String

    member __.Decode(ciphertext) = 
        ciphertext 
        |> Seq.mapi (fun i c -> 
            let shift = keyShifts.[i % keyLength]
            let index = (int c - int 'a' - shift + 26) % 26
            alphabet.[index])
        |> System.String
    
    new() = 
        let random = System.Random()
        let randomKey = 
            [1 .. 100] 
            |> Seq.map (fun _ -> alphabet.[random.Next(26)])
            |> System.String
        SimpleCipher(randomKey)