module ZebraPuzzle

open System.Collections.Generic

let solveZebraPuzzle () =
    let colors = ["red"; "green"; "ivory"; "yellow"; "blue"]
    let nationalities = ["Englishman"; "Spaniard"; "Ukrainian"; "Norwegian"; "Japanese"]
    let pets = ["dog"; "snail"; "fox"; "horse"; "zebra"]
    let drinks = ["coffee"; "tea"; "milk"; "orange juice"; "water"]
    let hobbies = ["dancing"; "painting"; "reading"; "football"; "chess"]

    let rec solve houses =
        match houses with
        | [] -> None
        | h::t ->
            let rec checkHouses houses =
                match houses with
                | [] -> solve t
                | h2::t2 ->
                    if h2.Color = h.Color then checkHouses t2
                    elif h2.Nationality = h.Nationality then checkHouses t2
                    elif h2.Pet = h.Pet then checkHouses t2
                    elif h2.Drink = h.Drink then checkHouses t2
                    elif h2.Hobby = h.Hobby then checkHouses t2
                    else checkHouses t2
            if checkHouses houses then Some h
            else solve t

    let rec generateHouses colors nationalities pets drinks hobbies =
        match colors, nationalities, pets, drinks, hobbies with
        | [], [], [], [], [] -> []
        | c::cs, n::ns, p::ps, d::ds, h::hs ->
            let house = { Color = c; Nationality = n; Pet = p; Drink = d; Hobby = h }
            let remainingHouses = generateHouses cs ns ps ds hs
            let validHouses = remainingHouses |> List.filter (fun h2 -> h2.Color <> c && h2.Nationality <> n && h2.Pet <> p && h2.Drink <> d && h2.Hobby <> h)
            validHouses |> List.map (fun h2 -> { house with Color = c; Nationality = n; Pet = p; Drink = d; Hobby = h }) @ validHouses

    let houses = generateHouses colors nationalities pets drinks hobbies
    solve houses

type House = { Color: string; Nationality: string; Pet: string; Drink: string; Hobby: string }

let answer =
    match solveZebraPuzzle () with
    | Some house -> 
        printfn "The person who drinks water lives in the %s house." house.Color
        printfn "The person who owns the zebra lives in the %s house." house.Color
    | None -> printfn "No solution found."