module CryptoSquare

open System

let normalize input =
    input.ToLower().Where(char.IsLetterOrDigit) |> Seq.toArray

let calculateDimensions length =
    let c = int (sqrt (float length))
    let r = if c * c < length then c + 1 else c
    (r, c)

let fillRectangle normalizedText (r, c) =
    normalizedText
    |> Seq.padSeq (fun _ -> ' ')
    |> Seq.chunkBySize (r * c)
    |> Seq.map (fun row -> row |> Seq.toArray)

let readColumns rectangle =
    let c = Array.length (Array.head rectangle)
    Array.init c (fun i -> rectangle |> Array.map (fun row -> row.[i]) |> Seq.toArray)

let ciphertext input =
    let normalizedText = normalize input
    let (r, c) = calculateDimensions (Seq.length normalizedText)
    let rectangle = fillRectangle normalizedText (r, c)
    let columns = readColumns rectangle
    columns
    |> Seq.map (fun col -> new string(col))
    |> String.concat " "