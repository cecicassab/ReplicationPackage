module Transpose

let transpose input =
    let maxLength = input |> List.map String.length |> List.max
    input
    |> List.map (fun row -> row.PadRight(maxLength))
    |> List.fold (fun acc row ->
        acc
        |> List.mapi (fun i col -> col + row.[i]))
        (List.replicate maxLength "")
    |> List.map (fun col -> col.TrimEnd())