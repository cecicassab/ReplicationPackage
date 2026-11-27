module CryptoSquare

open System

let ciphertext input =
    let normalizedText = input.Replace(" ", "").ToLower()
    let messageLength = normalizedText.Length

    let mutable cols = 0
    let mutable rows = 0
    while cols * rows < messageLength do
        if cols >= rows then
            rows <- rows + 1
        else
            cols <- cols + 1

    let rectangle = Array.init rows (fun r -> Array.init cols (fun c -> normalizedText.[r * cols + c]))

    let encodedText =
        rectangle
        |> Array.map (fun row -> row |> Array.map string |> String.concat "")
        |> String.concat " "

    encodedText