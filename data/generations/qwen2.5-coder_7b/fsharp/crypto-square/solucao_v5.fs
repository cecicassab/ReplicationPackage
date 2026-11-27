module CryptoSquare

open System

let normalize input =
    input.ToLower().Where(char.IsLetterOrDigit).ToArray()

let calculateDimensions length =
    let c = int (sqrt (float length))
    let r = if c * c < length then c + 1 else c
    (r, c)

let fillRectangle normalizedText (r, c) =
    normalizedText
    |> Array.append (Array.create (r * c - normalizedText.Length) ' ')
    |> Array.chunkBySize c

let ciphertext input =
    let normalized = normalize input
    let (r, c) = calculateDimensions normalized.Length
    let rectangle = fillRectangle normalized (r, c)
    rectangle |> Array.map (fun row -> new string(row)) |> String.concat " "