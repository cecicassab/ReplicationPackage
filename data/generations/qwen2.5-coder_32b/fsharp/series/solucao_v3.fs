module Series

let slices str length = 
    if length <= 0 || length > String.length str then
        []
    else
        [0 .. String.length str - length]
        |> List.map (fun i -> str.Substring(i, length))