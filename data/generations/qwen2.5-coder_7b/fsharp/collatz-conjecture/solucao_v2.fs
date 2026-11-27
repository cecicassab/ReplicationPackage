module CollatzConjecture

let rec steps (number: int): int option =
    if number <= 0 then None
    elif number = 1 then Some 0
    elif number % 2 = 0 then
        steps (number / 2) |> Option.map (fun x -> x + 1)
    else
        steps (number * 3 + 1) |> Option.map (fun x -> x + 1)