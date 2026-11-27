module Series

let slices str length =
    if String.length str < length then
        failwith "String length is less than requested slice length"
    
    let rec sliceHelper str index acc =
        if index + length > String.length str then
            acc
        else
            sliceHelper str (index + 1) (acc @ [str.[index..(index + length - 1)]])

    sliceHelper str 0 []