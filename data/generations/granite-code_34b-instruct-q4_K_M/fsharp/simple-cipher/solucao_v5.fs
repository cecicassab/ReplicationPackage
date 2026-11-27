module SimpleCipher

open System

type SimpleCipher(key: string) =
    
    let key = 
        let key = key.ToLower()
        if key.Length < 100 then
            let rnd = Random()
            let more = 100 - key.Length
            let more = String('a', more)
            let more = Array.init more.Length (fun _ -> more.[rnd.Next(more.Length)])
            let more = String(more)
            key + more
        else key
    
    member __.Key with get() = key
    
    member __.Encode(plaintext) = 
        let encode (c: char) (k: char) =
            let a = int c - int 'a'
            let b = int k - int 'a'
            let c = (a + b) % 26
            char (int 'a' + c)
        let encodeAll = Array.map2 encode (plaintext.ToLower().ToCharArray()) (key.ToCharArray())
        String(encodeAll)
    
    member __.Decode(ciphertext) = 
        let decode (c: char) (k: char) =
            let a = int c - int 'a'
            let b = int k - int 'a'
            let c = (a - b + 26) % 26
            char (int 'a' + c)
        let decodeAll = Array.map2 decode (ciphertext.ToLower().ToCharArray()) (key.ToCharArray())
        String(decodeAll)
    
    new() = SimpleCipher(Guid.NewGuid().ToString("n"))