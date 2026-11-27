module Transpose

let transpose (input: string): string =
    let lines = input.Split('\n')
    let width = lines |> Array.map (fun line -> line.Length) |> Array.max
    let height = lines.Length
    let result = Array.init width (fun _ -> Array.zeroCreate height)

    for y in 0..height-1 do
        let line = lines.[y]
        for x in 0..line.Length-1 do
            result.[x].[y] <- line.[x]

    result
    |> Array.map (fun row -> new string(row))
    |> String.concat "\n"