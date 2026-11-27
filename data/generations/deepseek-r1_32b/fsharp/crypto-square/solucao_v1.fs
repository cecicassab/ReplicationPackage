module CryptoSquare

open System

let ciphertext input = 
    let normalized = input |> Seq.filter Char.IsLetter |> Seq.map Char.ToLower |> string
    let L = normalized.Length
    if L = 0 then 
        ""
    else 
        let mutable r = int (Math.Sqrt (float L))
        let mutable c = 0
        if r = 0 then 
            r <- 1
            c <- 1
        else 
            c <- (L + r - 1) / r
            if c > r + 1 then 
                c <- r + 1
                if r * c < L then 
                    r <- r + 1
                    c <- r
        let totalLength = r * c
        let padded = normalized.PadRight(totalLength, ' ')
        let rows = [for i in 0..r-1 do yield padded.Substring(i * c, c)]
        let cipher = 
            [for j in 0..c-1 do 
                for i in 0..r-1 do 
                    yield rows.[i].[j]]
            |> string
        let chunks = 
            [for i in 0..c-1 do 
                let start = i * r
                let end' = start + r
                yield cipher.Substring(start, r)]
        String.Join(" ", chunks)