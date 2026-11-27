module Transpose

let transpose (input: string): string =
    let lines = input.Split('\n')
    let maxLineLength = lines |> Array.map (fun l -> l.Length) |> Array.max
    let linesPadded = lines |> Array.map (fun l -> l.PadLeft(maxLineLength))
    let transposed =
        [| for i in 0 .. maxLineLength - 1 do
            yield linesPadded |> Array.map (fun l -> l.[i]) |> String |> String.Concat |]
    String.Join("\n", transposed)