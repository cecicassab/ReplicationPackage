module CryptoSquare

open System

let ciphertext (input: string) =
    let normalized = input.ToLower().Replace(" ", "").Replace(",", "")
    let size = Math.Ceiling(Math.Sqrt(float normalized.Length)) |> int
    let rows = Math.Ceiling(float normalized.Length / float size) |> int
    let matrix = Array2D.create size rows ' '
    for i in 0..normalized.Length-1 do
        let x = i % size
        let y = i / size
        matrix.[x, y] <- normalized.[i]
    let result = new System.Text.StringBuilder()
    for y in 0..rows-1 do
        for x in 0..size-1 do
            if matrix.[x, y] <> ' ' then
                result.Append(matrix.[x, y]) |> ignore
        if y < rows - 1 then
            result.Append(' ') |> ignore
    result.ToString()