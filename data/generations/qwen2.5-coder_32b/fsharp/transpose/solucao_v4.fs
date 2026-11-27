module Transpose

let transpose input =
    let lines = input.Split('\n') |> Array.map Seq.toList
    let maxLength = lines |> Array.map List.length |> Array.max
    let paddedLines = lines |> Array.map (fun line -> line @ (List.replicate (maxLength - List.length line) ' '))
    let transposed = [0 .. maxLength - 1] |> List.map (fun col -> paddedLines |> Array.map (List.item col) |> Seq.filter ((<>) '\n') |> Seq.toList)
    transposed |> List.map (fun row -> new string(row |> Seq.toArray)) |> String.concat "\n"