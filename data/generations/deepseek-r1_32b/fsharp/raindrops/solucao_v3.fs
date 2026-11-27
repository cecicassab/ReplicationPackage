module Raindrops

let convert (number: int): string =
    let factors = [ (3, "Pling"); (5, "Plang"); (7, "Plong") ]
    let result = factors
                    |> List.fold (fun acc (divisor, sound) ->
                        if number % divisor = 0 then acc + sound else acc) ""
    if result = "" then string number else result