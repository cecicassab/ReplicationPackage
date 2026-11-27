module CryptoSquare

open System

let ciphertext input = 
    let normalized = 
        input 
        |> Seq.filter (fun c -> Char.IsLetter c) 
        |> Seq.map Char.ToLower 
        |> Seq.toArray 
        |> string
    let len = normalized.Length
    if len = 0 then 
        ""
    else
        let r = int (sqrt (float len))
        let (r, c) = 
            if r * r >= len then (r, r)
            elif r * (r + 1) >= len then (r, r + 1)
            else (r + 1, r + 1)
        let padded = normalized.PadRight(r * c, ' ')
        let rows = 
            [for i in 0..r-1 do 
                let start = i * c
                yield padded.Substring(start, c)]
        let cipher = 
            [for j in 0..c-1 do 
                let column = 
                    [for i in 0..r-1 do 
                        yield rows.[i].[j]]
                yield column |> String.Concat]
            |> String.Concat
        let chunks = 
            [for i in 0..c-1 do 
                let start = i * r
                yield cipher.Substring(start, r)]
        String.Join(" ", chunks)