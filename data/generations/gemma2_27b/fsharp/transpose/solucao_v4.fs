module Transpose

let transpose input =
    let rows = input.Split('\n')
    let maxLength = rows |> Seq.maxBy (fun row -> row.Length) |> String.length
    let paddedRows = rows |> Seq.map (fun row -> row.PadLeft(maxLength))
    let transposed = 
        [0 .. maxLength - 1]
        |> Seq.map (fun col ->
            paddedRows
            |> Seq.map (fun row -> row.[col])
            |> String.concat "")
    String.concat "\n" transposed