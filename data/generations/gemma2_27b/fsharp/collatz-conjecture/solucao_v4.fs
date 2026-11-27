module CollatzConjecture

let rec steps (number: int): int option =
    if number <= 0 then None
    elif number = 1 then Some 0
    else
        let nextNumber = if number % 2 = 0 then number / 2 else 3 * number + 1
        let recInner = steps nextNumber
        match recInner with
        | Some x -> Some (x + 1)
        | None -> None