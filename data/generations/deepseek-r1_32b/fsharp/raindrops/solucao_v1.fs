module Raindrops

let convert (number: int): string =
    let factors = [ (3, "Pling"); (5, "Plang"); (7, "Plong") ]
    let sounds = factors |> List.filter (fun (d, _) -> number % d = 0) |> List.map snd
    if List.isEmpty sounds then
        string number
    else
        sounds |> String.Concat