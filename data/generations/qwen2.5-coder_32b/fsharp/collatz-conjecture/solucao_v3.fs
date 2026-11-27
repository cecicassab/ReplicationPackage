module CollatzConjecture

let rec steps (number: int): int option =
    if number <= 0 then
        None
    else if number = 1 then
        Some 0
    else
        match number % 2 with
        | 0 -> steps (number / 2) |> Option.map ((+) 1)
        | _ -> steps (3 * number + 1) |> Option.map ((+) 1)