module Raindrops

let convert (number: int): string =
    let raindrops =
        [ (3, "Pling"); (5, "Plang"); (7, "Plong") ]
        |> List.filter (fun (divisor, sound) -> number % divisor = 0)
        |> List.map snd

    match raindrops with
    | [] -> string number
    | xs -> String.concat "" xs