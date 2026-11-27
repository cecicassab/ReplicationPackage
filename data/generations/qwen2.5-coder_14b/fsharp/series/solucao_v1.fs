module Series

let slices str length =
    if length > str.Length then
        []
    else
        [ for i in 0 .. str.Length - length -> str.Substring(i, length) ]