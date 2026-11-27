module Raindrops

let convert (number: int): string =
    let raindrops = [
        (3, "Pling");
        (5, "Plang");
        (7, "Plong")
    ]
    let isDivisible number factor = number % factor = 0
    let matches = raindrops |> List.filter (fun (factor, _) -> isDivisible number factor)
    let soundForMatch (factor, sound) = sound
    let sounds = matches |> List.map soundForMatch
    let concatenable = sounds |> List.filter (fun s -> s.Length > 0)
    let concatenate = String.concat ""
    let result = concatenate concatenable
    match result.Length with
    | 0 -> string number
    | _ -> result