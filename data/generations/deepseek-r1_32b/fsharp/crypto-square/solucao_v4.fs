module CryptoSquare

open System

let ciphertext input =
    let normalized = 
        input.ToLower()
        |> Seq.filter (fun c -> Char.IsLetter c)
        |> Seq.toArray
        |> string
    let L = normalized.Length
    if L = 0 then
        ""
    else
        let r = int (sqrt (float L))
        let c =
            if r * r >= L then
                r
            elif (r + 1) * r >= L then
                r + 1
            else
                r + 1
        let padded = normalized.PadRight(r * c, ' ')
        let cipher = 
            [for j in 0..c-1 do
                for i in 0..r-1 do
                    let index = i * c + j
                    yield padded[index]]
            |> string
        let chunks = 
            [for i in 0..c-1 do
                let start = i * r
                yield cipher.Substring(start, r)]
        String.Join(" ", chunks)