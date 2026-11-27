module CryptoSquare

open System

let ciphertext input =
    let normalizedText = input.Replace(" ", "").ToLower()
    let textLength = normalizedText.Length

    let mutable columns = 0
    let mutable rows = 0
    while columns * rows < textLength do
        if columns >= rows then
            columns <- columns + 1
        else
            rows <- rows + 1

    let mutable encodedText = ""
    for col in 0 .. columns - 1 do
        for row in 0 .. rows - 1 do
            let index = row * columns + col
            if index < textLength then
                encodedText <- encodedText + normalizedText.[index]
            else
                encodedText <- encodedText + " "

    let chunks = (encodedText.Length / rows)
    let mutable output = ""
    for i in 0 .. chunks - 1 do
        output <- output + encodedText.[i * rows .. (i + 1) * rows - 1] + " "

    output.Trim()