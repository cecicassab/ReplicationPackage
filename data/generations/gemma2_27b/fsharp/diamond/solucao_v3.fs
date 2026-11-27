module Diamond

let make letter =
    let alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ"
    let letterIndex = alphabet.IndexOf(letter)
    let maxSpaces = letterIndex

    let rec generateRow i =
        if i = 0 then
            "A"
        elif i = letterIndex then
            sprintf "%s%c%s" (String.replicate (maxSpaces - i) '·') letter (String.replicate (maxSpaces - i) '·')
        else
            let currentLetter = alphabet.[i]
            sprintf "%s%c%c%s" (String.replicate (maxSpaces - i) '·') currentLetter (String.replicate (2 * i - 1) '·') currentLetter (String.replicate (maxSpaces - i) '·')

    let rows = List.range 0 letterIndex |> List.map generateRow
    let reversedRows = List.rev (List.tail rows)
    String.concat "\n" (rows @ reversedRows)