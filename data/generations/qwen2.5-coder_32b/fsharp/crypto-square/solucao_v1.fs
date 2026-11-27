module CryptoSquare

open System

let ciphertext input =
    let normalize text =
        text
        |> Seq.filter Char.IsLetterOrDigit
        |> Seq.map Char.ToLower
        |> Seq.toArray

    let encode normalized =
        let length = Array.length normalized
        let c = int (ceil (sqrt (float length)))
        let r = (length + c - 1) / c

        let getChar i j =
            if i + j * c < length then normalized.[i + j * c] else ' '

        [ for j in 0 .. r - 1 do
            yield [ for i in 0 .. c - 1 do
                        yield getChar i j ]
                  |> Seq.toArray ]

    let format encoded =
        encoded
        |> Seq.map (fun row -> new string(row))
        |> Seq.toArray
        |> String.concat " "

    input
    |> normalize
    |> encode
    |> format