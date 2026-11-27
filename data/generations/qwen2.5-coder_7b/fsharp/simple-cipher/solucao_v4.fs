module SimpleCipher

type SimpleCipher(key: string) =
    
    let generateRandomKey(length: int) =
        let chars = Seq.map (fun _ -> System.Char.ToLower(System.Char.Parse(System.Random().Next(97, 123).ToString()))) (Seq.init length id)
        System.String(Array.ofSeq chars)
    
    let shiftChar(c: char, shift: int) =
        if c >= 'a' && c <= 'z' then
            let shifted = (int c - int 'a' + shift) % 26 + int 'a'
            char shifted
        else
            c
    
    let encodeChar(c: char, keyChar: char) =
        shiftChar(c, int keyChar - int 'a')
    
    let decodeChar(c: char, keyChar: char) =
        shiftChar(c, 26 - (int keyChar - int 'a'))
    
    let encode(plaintext: string) =
        let key = if String.IsNullOrEmpty(key) then generateRandomKey(100) else key
        let keySeq = Seq.cycle (Seq.map (fun c -> c) key)
        plaintext |> Seq.mapi (fun i c -> encodeChar(c, Seq.item i keySeq)) |> Seq.toArray |> System.String
    
    let decode(ciphertext: string) =
        let key = if String.IsNullOrEmpty(key) then generateRandomKey(100) else key
        let keySeq = Seq.cycle (Seq.map (fun c -> c) key)
        ciphertext |> Seq.mapi (fun i c -> decodeChar(c, Seq.item i keySeq)) |> Seq.toArray |> System.String
    
    member __.Key with get() = key
    
    member __.Encode(plaintext) = encode(plaintext)
    
    member __.Decode(ciphertext) = decode(ciphertext)
    
    new() = SimpleCipher(generateRandomKey(100))