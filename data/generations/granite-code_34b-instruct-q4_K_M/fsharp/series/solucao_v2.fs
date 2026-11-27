module Series

let slices (str: string) length =
    let rec slices' (str: string) length index =
        match length, index, str with
        | 0, _, _ -> [ "" ]
        | _, index, s when index >= s.Length -> []
        | _, index, s when index + length > s.Length -> [ s.Substring(index) ]
        | _, index, s ->
            [ s.Substring(index, length) ]
            @ slices' s length (index + 1)

    if length < 0 then
        failwith "Length cannot be negative"
    else if length > str.Length then
        failwith "Length cannot be greater than the string length"
    else
        slices' str length 0