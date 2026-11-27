module Diamond

let make letter =
    let charCode = int letter
    let aCharCode = int 'A'
    let width = 2 * (charCode - aCharCode) + 1
    let halfHeight = (width - 1) / 2

    let row n =
        let char = char (aCharCode + n)
        let spaces = abs (halfHeight - n)
        let padding = System.String(' ', spaces)
        padding + char.ToString() + padding

    let topHalf = [ for i in 0 .. halfHeight -> row i ]
    let bottomHalf = [ for i in (halfHeight - 1) .. -1 .. 0 -> row i ]
    let diamond = topHalf @ bottomHalf

    diamond |> String.concat "\n"