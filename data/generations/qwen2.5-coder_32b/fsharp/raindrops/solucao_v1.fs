module Raindrops

let convert (number: int): string =
    let sounds = [
        (3, "Pling")
        (5, "Plang")
        (7, "Plong")
    ]
    let result = sounds
                 |> List.filter (fun (divisor, _) -> number % divisor = 0)
                 |> List.map snd
                 |> String.concat ""
    if String.IsNullOrEmpty result then number.ToString() else result