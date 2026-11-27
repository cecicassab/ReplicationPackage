module CryptoSquare

open System

let ciphertext input =
    let normalize text =
        text.ToLower().Replace(" ", "").Replace(",", "").Replace(".", "").Replace("!", "").Replace("?", "")

    let length = input.Length
    let mutable c = int (sqrt (float length))
    while c * c < length do c <- c + 1
    let r = (length + c - 1) / c

    let normalized = normalize input
    let rectangle = Array.init r (fun i -> normalized.Substring(i * c, min c (length - i * c)))

    let mutable result = ""
    for i in 0 .. c - 1 do
        for j in 0 .. r - 1 do
            if i < rectangle.[j].Length then
                result <- result + string rectangle.[j].[i]
        if i < length % c then
            result <- result + " "

    result.TrimEnd()