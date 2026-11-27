module CryptoSquare

open System

let ciphertext input =
    let normalize (text: string) =
        text.ToLower().Replace(" ", "").Replace(",", "").Replace(".", "").Replace("!", "").Replace("?", "")

    let length = input.Length
    let mutable c = int (sqrt (float length))
    while c * (c - 1) < length do c <- c + 1
    let r = (length + c - 1) / c

    let normalized = normalize input
    let rectangle = 
        [ for i in 0 .. r - 1 do
            yield [ for j in 0 .. c - 1 do
                        if i * c + j < length then yield normalized.[i * c + j] else yield ' ' ] ]

    let encoded = 
        [ for j in 0 .. c - 1 do
            yield [ for i in 0 .. r - 1 do
                        if j < List.length rectangle.[i] then yield rectangle.[i].[j] else yield ' ' ] ]

    let result = 
        encoded 
        |> List.map (fun col -> new string(col |> List.toArray))
        |> String.concat " "

    result