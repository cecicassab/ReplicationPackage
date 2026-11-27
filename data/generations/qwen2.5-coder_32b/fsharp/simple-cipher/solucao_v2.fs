module SimpleCipher

type SimpleCipher(key: string) =
    let key = if key = "" then System.String(Array.init 100 (fun _ -> char (System.Random().Next(97, 123))) else key
    
    member __.Key with get() = key
    
    member __.Encode(plaintext) = 
        let shiftChar (c: char) (k: char) = 
            let shift = int k - int 'a'
            let newCharCode = (int c - int 'a' + shift) % 26 + int 'a'
            char newCharCode
        Seq.zip plaintext (Seq.cycle key)
        |> Seq.map (fun (p, k) -> shiftChar p k)
        |> Seq.toArray
        |> System.String
    
    member __.Decode(ciphertext) = 
        let shiftChar (c: char) (k: char) = 
            let shift = int k - int 'a'
            let newCharCode = (int c - int 'a' - shift + 26) % 26 + int 'a'
            char newCharCode
        Seq.zip ciphertext (Seq.cycle key)
        |> Seq.map (fun (c, k) -> shiftChar c k)
        |> Seq.toArray
        |> System.String
    
    new() = SimpleCipher("")