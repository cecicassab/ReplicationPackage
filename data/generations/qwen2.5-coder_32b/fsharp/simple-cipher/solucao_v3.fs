module SimpleCipher

type SimpleCipher(key: string) =
    let key = if System.String.IsNullOrEmpty(key) then System.String.Concat(System.Linq.Enumerable.Repeat("abcdefghijklmnopqrstuvwxyz", 5)) else key
    let shiftChar (c: char) (shift: int) =
        if System.Char.IsLower(c) then
            let shifted = (int c - int 'a' + shift) % 26
            char (shifted + int 'a')
        else
            c
    
    member __.Key with get() = key
    
    member __.Encode(plaintext) =
        plaintext
        |> Seq.mapi (fun i c -> shiftChar c (int key.[i % key.Length] - int 'a'))
        |> System.String.Concat
    
    member __.Decode(ciphertext) =
        ciphertext
        |> Seq.mapi (fun i c -> shiftChar c (26 - (int key.[i % key.Length] - int 'a')))
        |> System.String.Concat
    
    new() = SimpleCipher(System.String.Concat(System.Linq.Enumerable.Repeat("abcdefghijklmnopqrstuvwxyz", 5)))