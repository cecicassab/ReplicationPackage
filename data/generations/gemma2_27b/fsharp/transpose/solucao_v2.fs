module Transpose

let transpose input =
    let rows = input.Split('\n')
    let maxWidth = rows |> Array.maxBy (fun row -> row.Length) |> String.length
    let paddedRows = rows |> Array.map (fun row -> row.PadLeft(maxWidth, ' '))
    let transposed = 
        [0..maxWidth - 1]
        |> List.map (fun col -> 
            paddedRows
            |> Array.map (fun row -> row.[col])
            |> String.concat "")
    String.concat "\n" transposed