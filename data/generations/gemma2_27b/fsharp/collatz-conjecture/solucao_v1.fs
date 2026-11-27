module CollatzConjecture

let rec steps (number: int): int option =
    if number <= 0 then None
    elif number = 1 then Some 0
    else
        let nextNumber = if number % 2 = 0 then number / 2 else 3 * number + 1
        let rec innerSteps n acc =
            match steps n with
            | Some x -> Some (acc + x)
            | None -> None
        innerSteps nextNumber 1