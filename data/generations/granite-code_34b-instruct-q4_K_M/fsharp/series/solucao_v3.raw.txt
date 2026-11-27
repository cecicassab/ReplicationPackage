module Series

let slices (str:string) length =
    let digits = str |> Seq.toList
    let rec slices' acc i =
        if i + length > digits.Length then acc
        else
            let s = digits.GetSlice(i, i + length - 1)
            slices' (acc @ [s]) (i + 1)
    slices' [] 0