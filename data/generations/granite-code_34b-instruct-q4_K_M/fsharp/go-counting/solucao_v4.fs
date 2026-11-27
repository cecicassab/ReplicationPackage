module GoCounting

let count (board: string []): int [] =
    let rows = board |> Array.length
    let cols = board.[0] |> Seq.length
    let mutable territory = Array.zeroCreate rows
    for i in 0..rows-1 do
        territory.[i] <- Array.zeroCreate cols
    // TODO: implement this function
    territory