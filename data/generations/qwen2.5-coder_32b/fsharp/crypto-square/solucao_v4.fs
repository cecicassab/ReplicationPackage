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
        let c = Math.Ceiling(Math.Sqrt(float length)) |> int
        let r = (length + c - 1) / c

        let rec buildRows acc index =
            if index >= length then acc
            else
                let row = normalized.[index .. min (index + c - 1) (length - 1)]
                buildRows (Array.append acc [| row |]) (index + c)

        let rows = buildRows [||] 0

        let rec buildColumns acc col =
            if col >= c then acc
            else
                let column =
                    rows
                    |> Array.map (fun row -> if col < Array.length row then row.[col] else ' ')
                    |> String
                buildColumns (Array.append acc [| column |]) (col + 1)

        let columns = buildColumns [||] 0

        String.concat " " columns

    input
    |> normalize
    |> encode