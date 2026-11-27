module CryptoSquare

open System

let ciphertext input =
    let normalizedText = input.Replace(" ", "").ToLower()
    let messageLength = normalizedText.Length

    let mutable rows = 0
    let mutable cols = 0
    while rows * cols < messageLength do
        if cols >= rows then
            rows <- rows + 1
        else
            cols <- cols + 1

    let textMatrix = Array2D.init rows cols (fun i j ->
        if i * cols + j < messageLength then normalizedText.[i * cols + j] else ' ')

    let encodedText =
        seq {
            for j in 0 .. cols - 1 do
                yield String.Join("", seq { for i in 0 .. rows - 1 -> textMatrix.[i, j] })
        }
        |> String.concat " "

    encodedText