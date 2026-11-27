module CryptoSquare

open System

let ciphertext input =
    let normalizedText = input.Replace(" ", "").ToLower()
    let textLength = normalizedText.Length

    let mutable cols = 0
    let mutable rows = 0
    while cols * rows < textLength do
        if cols >= rows then
            rows <- rows + 1
        else
            cols <- cols + 1

    let mutable encodedText = ""
    for col in 0 .. cols - 1 do
        for row in 0 .. rows - 1 do
            let index = row * cols + col
            if index < textLength then
                encodedText <- encodedText + normalizedText.[index]
            else
                encodedText <- encodedText + " "

    let chunks = encodedText.Split([| ' ' |], StringSplitOptions.RemoveEmptyEntries)
    let chunkSize = rows
    let mutable result = ""
    for i in 0 .. (chunks.Length - 1) / chunkSize do
        let chunkStart = i * chunkSize
        let chunkEnd = min (chunkStart + chunkSize) chunks.Length
        result <- result + String.Join(" ", chunks.[chunkStart .. chunkEnd - 1]) + " "

    result.Trim()