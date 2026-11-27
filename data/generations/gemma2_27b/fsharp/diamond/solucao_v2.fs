module Diamond

let make letter =
    let alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ"
    let letterIndex = alphabet.IndexOf(letter)
    let diamondSize = letterIndex * 2 + 1

    let rec buildRow i =
        if i = letterIndex then
            [letter]
        else
            let currentLetter = alphabet.[i]
            [currentLetter; currentLetter]

    let rec buildDiamond rows =
        match rows with
        | 0 -> []
        | _ ->
            let row = buildRow (rows - 1)
            let spaces = String.replicate (abs(rows - letterIndex)) '·'
            spaces + String.Join "" row + spaces :: buildDiamond (rows - 1)

    buildDiamond diamondSize