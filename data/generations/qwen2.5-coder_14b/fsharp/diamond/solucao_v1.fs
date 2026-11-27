module Diamond

let make letter =
    let charCode = int letter
    let aCharCode = int 'A'
    let size = charCode - aCharCode + 1
    let range = [0 .. size - 1] @ [size - 2 .. -1 .. 0]

    let row i =
        let char = char (aCharCode + i)
        let spaces = abs (size - 1 - i)
        let padding = System.String(' ', spaces)
        sprintf "%s%c%s" padding char padding

    range |> List.map row |> String.concat "\n"