module CryptoSquare

open System

let ciphertext (input: string) =
    let normalized = input.ToCharArray() |> Array.filter (fun c -> Char.IsLetter c) |> Array.map Char.ToLower
    let rows = Math.Ceiling(Math.Sqrt(float normalized.Length))
    let cols = Math.Ceiling(float normalized.Length / rows)
    let matrix = Array2D.zeroCreate (int rows) (int cols)
    for i in 0..normalized.Length-1 do
        matrix.[int (Math.Floor(float i / cols)), int (i % cols)] <- normalized.[i]
    matrix |> Array2D.flatten |> Array.filter (fun c -> c <> '\000') |> Array.map string |> String.concat " "