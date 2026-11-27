module Series

let slices str length =
    if String.length str < length then
        failwith "String length is less than requested slice length"
    
    let rec sliceAcc str acc i =
        if i + length > String.length str then
            acc
        else
            sliceAcc str (acc @ [str.[i..(i + length - 1)]]) (i + 1)

    sliceAcc str [] 0