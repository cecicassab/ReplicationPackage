module Raindrops

let convert (number: int): string =
    let raindrops = [
        (3, "Pling");
        (5, "Plang");
        (7, "Plong")
    ]
    let isDivisible number divisor = number % divisor = 0
    let addDropToResult (result, drop) = result + drop
    let getRaindrops number raindrops =
        raindrops
        |> List.filter (fun (divisor, _) -> isDivisible number divisor)
        |> List.map snd
        |> List.fold addDropToResult ""
    if number = 0 then "0"
    else getRaindrops number raindrops