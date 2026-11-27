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

    let rec buildRectangle (text: string) (row: int) (col: int) (acc: string list) =
        if row = rows then
            acc
        else
            let newAcc =
                if col < cols then
                    let index = row * cols + col
                    if index < messageLength then
                        acc @ [ normalizedText.[index] ]
                    else
                        acc @ [ ' ' ]
                else
                    acc
            buildRectangle text (row + 1) 0 newAcc

    let encodedText = buildRectangle normalizedText 0 0 []
    
    let rec formatOutput (text: string list) (acc: string) (i: int) =
        if i >= rows then
            acc
        else
            let chunk = String.Join("", text.[i * cols .. (i + 1) * cols - 1])
            formatOutput text (acc + chunk + " ") (i + 1)

    formatOutput encodedText "" 0