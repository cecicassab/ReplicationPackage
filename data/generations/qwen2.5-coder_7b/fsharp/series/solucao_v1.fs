module Series

let slices str length = 
    if length > String.length str then
        []
    else
        [ for i in 0 .. String.length str - length do
            yield str.Substring(i, length) ]