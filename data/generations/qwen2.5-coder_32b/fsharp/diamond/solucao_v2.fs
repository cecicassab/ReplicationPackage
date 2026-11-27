module Diamond

let make letter =
    let rec spaces n = if n = 0 then "" else " " + spaces (n - 1)
    let rec letters ch n =
        if n = 0 then ""
        elif n = 1 then string ch
        else string ch + spaces (n - 2) + string ch
    let rec buildDiamond ch maxCh =
        if ch > maxCh then []
        else
            let numSpaces = int maxCh - int ch
            let numLetters = if ch = 'A' then 1 else 2 * (int ch - int 'A') + 1
            (spaces numSpaces + letters ch numLetters + spaces numSpaces) :: buildDiamond (char (int ch + 1)) maxCh
    let top = buildDiamond 'A' letter
    let bottom = List.rev (List.tail top)
    top @ bottom
    |> String.concat "\n"