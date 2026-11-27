module CryptoSquare

open System

let ciphertext input =
    let normalize text =
        text.ToLower() |> Seq.filter Char.IsLetterOrDigit |> Seq.toArray

    let length = normalize input |> Array.length
    let c = int (ceil (sqrt (float length)))
    let r = (length + c - 1) / c

    let rectangle =
        normalize input
        |> Array.chunkBySize c
        |> Array.map (fun row -> row |> Array.padRight c ' ')

    let encoded =
        [ for col in 0 .. c - 1 do
            for row in rectangle do
                yield row.[col] ]

    encoded
    |> Seq.chunkBySize r
    |> Seq.map (System.String)
    |> String.concat " "