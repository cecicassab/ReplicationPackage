module Series

let slices str length =
    if length <= 0 || str.Length < length then
        []
    else
        let substrings = []
        for i in 0 .. (str.Length - length) do
            substrings <- str.Substring(i, length) :: substrings
        List.rev substrings