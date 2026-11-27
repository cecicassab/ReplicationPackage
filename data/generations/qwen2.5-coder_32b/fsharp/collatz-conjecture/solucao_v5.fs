module CollatzConjecture

let rec steps (number: int): int option =
    match number with
    | _ when number <= 0 -> None
    | 1 -> Some 0
    | _ when number % 2 = 0 -> steps (number / 2) |> Option.map ((+) 1)
    | _ -> steps (3 * number + 1) |> Option.map ((+) 1)