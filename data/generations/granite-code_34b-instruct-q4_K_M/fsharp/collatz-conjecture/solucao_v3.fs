module CollatzConjecture

let rec steps number =
    match number with
    | 1 -> Some 0
    | n when n % 2 = 0 -> (steps (n / 2)) |> Option.map ((+) 1)
    | n -> (steps (3 * n + 1)) |> Option.map ((+) 1)