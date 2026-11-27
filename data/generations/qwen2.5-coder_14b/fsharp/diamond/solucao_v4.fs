module Diamond

let make letter =
    let charCode = int letter
    let aCharCode = int 'A'
    let size = charCode - aCharCode + 1
    let halfSize = size / 2

    let row n =
        let charN = char (aCharCode + n)
        let spaces = abs (halfSize - n)
        let letters = if n = 0 || n = size - 1 then charN else sprintf "%c%c" charN charN
        System.String(' ', spaces) + letters + System.String(' ', spaces)

    [ for i in 0 .. size - 1 -> row i ] @ [ for i in size - 2 .. -1 .. 0 -> row i ]
    |> String.concat "\n"