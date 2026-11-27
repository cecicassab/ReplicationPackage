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
    let rectangle = Array.init r (fun i -> Array.init c (fun j -> if i * c + j < length then normalized.[i * c + j] else ' '))

    let columns = Array.init c (fun j -> Array.init r (fun i -> rectangle.[i].[j]))

    let encoded = columns |> Array.map (fun col -> new string(col) |> fun s -> if s.Trim().Length = r then s else s.TrimEnd() + " ")

    String.concat " " encoded