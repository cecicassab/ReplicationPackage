module Transpose

let transpose (input: string) =
    let lines = input.Split('\n')
    let maxLineLength = lines |> Array.map (fun x -> x.Length) |> Array.max

    let linesPadded =
        lines
        |> Array.map (fun line ->
            let missingLength = maxLineLength - line.Length
            let padding = String.replicate missingLength " "
            line + padding)

    let transposed =
        [| for i in 0 .. maxLineLength - 1 do
            yield String.replicate maxLineLength " " |> Seq.toArray
        |]

    for i in 0 .. linesPadded.Length - 1 do
        for j in 0 .. linesPadded.[i].Length - 1 do
            transposed.[j].[i] <- linesPadded.[i].[j]

    transposed
    |> Array.map (fun x -> new string(x))
    |> String.concat "\n"