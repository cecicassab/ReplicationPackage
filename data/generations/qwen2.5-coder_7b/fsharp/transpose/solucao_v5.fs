module Transpose

let transpose input =
    let rows = input.Split('\n') |> Array.map (fun row -> row.ToCharArray())
    let maxLen = rows |> Array.maxBy Array.length |> Array.length
    let paddedRows = rows |> Array.map (fun row -> row |> Array.append (Array.create (maxLen - row.Length) ' '))
    let transposed = 
        [ for col in 0 .. maxLen - 1 do
              yield paddedRows |> Array.map (fun row -> row.[col]) ]
    transposed |> Array.map (fun row -> new string(row)) |> Array.concat |> fun s -> s.Replace("\n", "")