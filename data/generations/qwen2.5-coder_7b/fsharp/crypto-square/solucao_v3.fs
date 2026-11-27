module CryptoSquare

open System

let normalize input =
    input.ToLower()
    |> Seq.filter Char.IsLetterOrDigit
    |> Seq.toArray

let calculateDimensions length =
    let c = int (ceil (sqrt (float length)))
    let r = int (ceil (float length / float c))
    (r, c)

let padMessage message (r, c) =
    message
    |> Seq.padTo (r * c) ' '
    |> Seq.toArray

let transpose matrix =
    let rows = Array.length matrix
    let cols = Array.length matrix.[0]
    Array.init cols (fun i -> Array.init rows (fun j -> matrix.[j].[i]))

let ciphertext input =
    let normalized = normalize input
    let (r, c) = calculateDimensions (Array.length normalized)
    let padded = padMessage normalized (r, c)
    let matrix = Array.chunkBySize c padded
    let transposed = transpose matrix
    transposed
    |> Array.map (fun row -> new string(row))
    |> String.concat " "