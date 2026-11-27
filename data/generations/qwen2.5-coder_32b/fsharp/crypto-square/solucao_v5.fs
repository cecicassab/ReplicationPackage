module CryptoSquare

open System

let ciphertext input =
    let normalize text =
        text.ToLower() |> Seq.filter Char.IsLetterOrDigit |> Seq.toArray

    let encode normalized =
        let length = Array.length normalized
        let c = int (ceil (sqrt (float length)))
        let r = (length + c - 1) / c
        let padded = Array.append normalized (Array.create (c * r - length) ' ')
        [ for col in 0 .. c - 1 do
            for row in 0 .. r - 1 do
                yield padded.[row * c + col] ]
        |> Seq.chunkBySize r
        |> Seq.map (fun chunk -> new string(chunk))
        |> String.concat " "

    input |> normalize |> encode