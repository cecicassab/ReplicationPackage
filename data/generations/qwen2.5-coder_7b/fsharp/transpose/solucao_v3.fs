module Transpose

let transpose input =
    let maxLength = input |> List.map List.length |> List.max
    input
    |> List.map (fun row -> row |> List.padLeft maxLength ' ')
    |> List.transpose
    |> List.map (fun row -> row |> List.filter ((<>) ' '))