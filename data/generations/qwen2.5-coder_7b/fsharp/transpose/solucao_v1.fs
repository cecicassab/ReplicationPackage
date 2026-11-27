module Transpose

let transpose input =
    let maxLen = input |> List.map String.length |> List.max
    input
    |> List.map (fun row -> row.PadRight(maxLen))
    |> List.foldBack (fun row acc ->
        acc |> List.mapi (fun i col -> col + row.[i]))
        (List.replicate maxLen "")