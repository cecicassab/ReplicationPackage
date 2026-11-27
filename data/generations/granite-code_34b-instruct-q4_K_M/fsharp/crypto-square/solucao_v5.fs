module CryptoSquare

open System

let ciphertext (input: string) =
    let normalized = input.ToLower() |> Seq.filter (fun c -> Char.IsLetter c) |> Seq.toArray
    let size =
        let s = float (normalized.Length) |> sqrt |> ceil |> int
        if s * s >= normalized.Length then s else s + 1
    let rows =
        normalized
        |> Array.chunkBySize size
        |> Array.map (fun r -> new String(r))
    String.Join(" ", rows)