module Raindrops

let convert (number: int): string =
    let sounds = [ (3, "Pling"); (5, "Plang"); (7, "Plong") ]
    let applicable = 
        sounds 
        |> List.choose (fun (d, s) -> 
            if number % d = 0 then Some(s) else None)
    if applicable.IsEmpty then
        string number
    else
        applicable |> String.concat ""