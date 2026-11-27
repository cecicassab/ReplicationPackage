module Raindrops

let convert (number: int): string = 
    let sounds = [ (3, "Pling"); (5, "Plang"); (7, "Plong") ]
    let result = 
        sounds
        |> List.fold (fun acc (divisor, sound) ->
            if number % divisor = 0 then acc + sound else acc
        ) ""
    if result = "" then string number else result