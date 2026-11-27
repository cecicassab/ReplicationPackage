module SimpleCipher

type SimpleCipher(key: string) =
    let key = if key = "" then System.Text.Encoding.ASCII.GetString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(100)) |> Seq.map (fun b -> char (b % 26 + int 'a')) |> Seq.toArray else key
    
    member __.Key with get() = key
    
    member __.Encode(plaintext) = 
        plaintext 
        |> Seq.mapi (fun i c -> char ((int c - int 'a' + int key.[i % key.Length] - int 'a') % 26 + int 'a'))
        |> Seq.toArray
        |> System.String
    
    member __.Decode(ciphertext) = 
        ciphertext 
        |> Seq.mapi (fun i c -> char ((int c - int 'a' - (int key.[i % key.Length] - int 'a') + 26) % 26 + int 'a'))
        |> Seq.toArray
        |> System.String
    
    new() = SimpleCipher("")