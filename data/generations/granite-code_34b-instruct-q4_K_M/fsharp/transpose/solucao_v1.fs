module Transpose

let transpose (input: string) =
    let lines = input.Split('\n')
    let width = lines |> Array.map (fun s -> s.Length) |> Array.max
    let height = lines.Length
    let result = Array.init width (fun _ -> Array.zeroCreate height)
    for y in 0..height-1 do
        let line = lines.[y]
        for x in 0..line.Length-1 do
            result.[x].[y] <- line.[x]
    for y in 0..height-1 do
        for x in line.Length..width-1 do
            result.[x].[y] <- ' '
    result
    |> Array.map (fun row -> new string(row))
    |> String.concat "\n"