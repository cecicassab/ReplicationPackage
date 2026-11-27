module Transpose

let transpose input =
    let maxLength = input |> List.map String.length |> List.max
    let paddedInput = input |> List.map (fun s -> s.PadLeft(maxLength, ' '))
    let transposed = 
        [ for col in 0 .. maxLength - 1 do
            yield paddedInput |> List.map (fun s -> s.[col]) |> System.String ]
    transposed