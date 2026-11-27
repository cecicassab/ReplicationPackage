module Series

let slices str length =
    let len = str.Length
    if length <= 0 || len < length then
        []
    else
        [ for i in 0 .. (len - length) do
            yield str.Substring(i, length) ]