module CryptoSquare

open System

let normalize input =
    input.ToLower().Where(char.IsLetterOrDigit) |> Seq.toArray

let calculateDimensions length =
    let c = int (sqrt (float length))
    let r = if c * c < length then c + 1 else c
    (r, c)

let padMessage message (r, c) =
    message |> Seq.append (Seq.replicate (r * c - Seq.length message) ' ')

let encode input =
    let message = normalize input
    let (r, c) = calculateDimensions (Seq.length message)
    let paddedMessage = padMessage message (r, c)
    let columns = Array.create c (Seq.empty<char>)
    for ch in paddedMessage do
        columns.[Array.findIndex ((=) ch) paddedMessage] <- Seq.append columns.[Array.findIndex ((=) ch) paddedMessage] (Seq.singleton ch)
    columns |> Array.map Seq.toArray |> Seq.map (fun col -> new string(col)) |> Seq.toArray |> String.concat " "