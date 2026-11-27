module ZebraPuzzle

open System.Collections.Generic

let solveZebraPuzzle () =
    let houses = [1 .. 5]
    let colors = ["red"; "green"; "ivory"; "yellow"; "blue"]
    let nationalities = ["Englishman"; "Spaniard"; "Ukrainian"; "Norwegian"; "Japanese"]
    let pets = ["dog"; "snail"; "fox"; "horse"; "zebra"]
    let drinks = ["coffee"; "tea"; "milk"; "orange juice"; "water"]
    let hobbies = ["dancing"; "painting"; "reading"; "football"; "chess"]

    let rec solve houses colors nationalities pets drinks hobbies =
        match houses with
        | [] -> None
        | h::hs ->
            match colors with
            | [] -> None
            | c::cs ->
                match nationalities with
                | [] -> None
                | n::ns ->
                    match pets with
                    | [] -> None
                    | p::ps ->
                        match drinks with
                        | [] -> None
                        | d::ds ->
                            match hobbies with
                            | [] -> None
                            | hb::hbs ->
                                let house = (h, c, n, p, d, hb)
                                if
                                    h = 1 && n = "Norwegian" &&
                                    h = 3 && hb = "reading" &&
                                    h = 4 && hb = "painting" &&
                                    h = 5 && hb = "chess" &&
                                    h = 2 && c = "green" && d = "coffee" &&
                                    h = 3 && c = "ivory" && c = "green" &&
                                    h = 4 && c = "yellow" && hb = "painting" &&
                                    h = 5 && c = "blue" && n = "Norwegian" &&
                                    h = 2 && n = "Englishman" && c = "red" &&
                                    h = 3 && n = "Spaniard" && p = "dog" &&
                                    h = 4 && n = "Ukrainian" && d = "tea" &&
                                    h = 5 && n = "Japanese" && hb = "chess" &&
                                    h = 2 && p = "snail" && hb = "dancing" &&
                                    h = 3 && p = "fox" && n = "Norwegian" &&
                                    h = 4 && p = "horse" && hb = "painting" &&
                                    h = 5 && p = "zebra" && n = "Japanese" &&
                                    h = 2 && d = "milk" && h = 3 && d = "orange juice" && h = 4 && d = "water" && h = 5 && d = "coffee"
                                then Some house
                                else
                                    match solve hs cs ns ps ds hbs with
                                    | Some result -> Some result
                                    | None -> solve houses cs ns ps ds hbs
                            | _ -> solve houses cs ns ps ds hobbies
                        | _ -> solve houses cs ns ps drinks hbs
                    | _ -> solve houses cs nationalities ps drinks hbs
                | _ -> solve houses colors nationalities ps drinks hbs
            | _ -> solve houses colors nationalities pets drinks hbs
        | _ -> None

    solve houses colors nationalities pets drinks hobbies