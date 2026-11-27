module CollatzConjecture

let rec steps (number: int): int option =
    if number <= 0 then None
    elif number = 1 then Some 0
    elif number % 2 = 0 then
        match steps (number / 2) with
        | Some count -> Some (count + 1)
        | None -> None
    else
        match steps (number * 3 + 1) with
        | Some count -> Some (count + 1)
        | None -> None