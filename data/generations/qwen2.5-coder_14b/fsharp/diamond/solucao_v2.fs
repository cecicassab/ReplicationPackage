module Diamond

let make letter =
    let charCode = int letter
    let aCharCode = int 'A'
    let size = charCode - aCharCode + 1

    let row n =
        let c = char (aCharCode + n)
        let spaces = ' ' * (size - n - 1)
        spaces + string c + (if n > 0 then string c else "") + spaces

    let topHalf = [ for i in 0 .. size - 1 -> row i ]
    let bottomHalf = List.rev [ for i in size - 2 .. -1 .. 0 -> row i ]
    topHalf @ bottomHalf