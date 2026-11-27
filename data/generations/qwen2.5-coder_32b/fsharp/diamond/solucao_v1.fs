module Diamond

let make letter =
    let rec spaces n = if n = 0 then "" else " " + spaces (n - 1)
    let rec letters c n =
        if n = 0 then ""
        elif n = 1 then string c
        else string c + spaces (n - 2) + string c
    let rec diamondRows c maxC =
        if c > maxC then []
        else (spaces (int maxC - int c) + letters c ((int c - int 'A') * 2 + 1) + spaces (int maxC - int c)) :: diamondRows (char (int c + 1)) maxC
    let rows = diamondRows 'A' letter
    rows @ (List.rev (List.tail rows))