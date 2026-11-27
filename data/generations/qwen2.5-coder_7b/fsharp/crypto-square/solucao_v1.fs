module CryptoSquare

open System

let normalize input =
    input.ToLower().Where(char.IsLetterOrDigit).ToArray()

let calculateDimensions length =
    let c = int (ceil (sqrt (float length)))
    let r = int (ceil (float (length / c)))
    (r, c)

let padMessage message (r, c) =
    message |> Array.append (Array.create (r * c - message.Length) ' ')

let encodeRow row c =
    row.[..c-1] |> Seq.map string |> Seq.concat

let ciphertext input =
    let normalized = normalize input
    let (r, c) = calculateDimensions normalized.Length
    let padded = padMessage normalized (r, c)
    let encodedRows = padded |> Array.chunkBySize c |> Array.map encodeRow c
    encodedRows |> Seq.map string |> Seq.concat |> Seq.chunkBySize r |> Seq.map (fun x -> new string(x)) |> Seq.concat