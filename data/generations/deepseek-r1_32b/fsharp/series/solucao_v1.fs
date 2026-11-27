module Series

let slices str length =
    if length <= 0 || length > str.Length then
        []
    else
        [ for i in 0 .. (str.Length - length) do
            yield str.Substring(i, length) ]