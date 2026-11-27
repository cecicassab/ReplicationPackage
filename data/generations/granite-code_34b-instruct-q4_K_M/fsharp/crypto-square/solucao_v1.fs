module CryptoSquare

open System

let ciphertext (input: string) =
    let normalized = input.ToLower().Replace(" ", "").Replace(",", "")
    let size = int(Math.Ceiling(Math.Sqrt(float normalized.Length)))
    let rectangular = normalized.PadRight(size * size, ' ')
    let rows = [| for i in 0..size-1 -> rectangular.Substring(i*size, size) |]
    String.Join(" ", rows)