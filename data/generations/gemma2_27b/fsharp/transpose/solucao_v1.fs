module Transpose

let transpose input =
    let rows = input.Split('\n')
    let maxWidth = rows |> Seq.maxBy (fun row -> row.Length) |> String.length

    let paddedRows = rows |> Seq.map (fun row -> row.PadLeft(maxWidth, ' '))

    let transposed =
        [1..maxWidth]
        |> Seq.map (fun col ->
            paddedRows
            |> Seq.map (fun row -> row.[col - 1])
            |> String.concat "")

    String.concat "\n" transposed