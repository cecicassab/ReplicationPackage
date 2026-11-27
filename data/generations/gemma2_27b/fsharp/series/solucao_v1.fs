module Series

let slices str length =
    if String.length str < length then
        failwith "String length is less than requested slice length"
    
    let rec sliceAcc acc i =
        if i + length > String.length str then
            acc
        else
            sliceAcc (str.[i..(i + length - 1)] :: acc) (i + 1)

    sliceAcc [] 0