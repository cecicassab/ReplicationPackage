module Diamond

let make letter =
    let alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ"
    let letterIndex = alphabet.IndexOf(letter)
    let diamondSize = 2 * letterIndex + 1

    let rec buildRow i =
        if i = letterIndex then
            [letter]
        else
            let currentLetter = alphabet.[i]
            [currentLetter; currentLetter]

    let rec buildDiamond rows =
        match rows with
        | [] -> []
        | row :: rest ->
            let spaces = (diamondSize - List.length row) / 2
            let rowString = String.replicate spaces ' ' + String.concat "" row + String.replicate spaces ' '
            rowString :: buildDiamond rest

    let rows = List.mapi (fun i _ -> buildRow (if i <= letterIndex then i else 2 * letterIndex - i)) (List.range 0 diamondSize)
    buildDiamond (List.rev rows @ rows)