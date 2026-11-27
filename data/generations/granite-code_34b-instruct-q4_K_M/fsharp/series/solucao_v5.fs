module Series

let slices (str:string) length =
    let digits = str |> Seq.toList
    let rec slices' acc i =
        if i + length > digits.Length then acc
        else
            let slice = digits.[(i)..(i + length - 1)]
            slices' (slice::acc) (i + 1)
    slices' [] 0