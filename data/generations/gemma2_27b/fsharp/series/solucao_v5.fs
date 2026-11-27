module Series

let slices str length =
    if String.length str < length then
        failwith "String length is less than requested slice length"
    
    let rec loop i acc =
        if i + length > String.length str then
            acc
        else
            loop (i + 1) (acc @ [str.[i..(i + length - 1)]])

    loop 0 []