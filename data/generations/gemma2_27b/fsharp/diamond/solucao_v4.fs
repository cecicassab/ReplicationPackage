module Diamond

let make letter =
    let alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ"
    let letterIndex = alphabet.IndexOf(letter)
    let maxSpaces = letterIndex

    let rec generateRow i =
        if i = letterIndex then
            " ".PadLeft(maxSpaces) + letter + " ".PadLeft(maxSpaces)
        else
            let currentLetter = alphabet.[i]
            " ".PadLeft(maxSpaces - i) + currentLetter + " ".PadLeft(2 * i - 1) + currentLetter + " ".PadLeft(maxSpaces - i)

    let rows = List.range 0 letterIndex |> List.map generateRow
    let reversedRows = List.rev (List.tail rows)
    String.concat "\n" (rows @ reversedRows)