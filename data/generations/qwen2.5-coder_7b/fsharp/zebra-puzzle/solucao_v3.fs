module ZebraPuzzle

type House = {
    Color: string
    Nationality: string
    Pet: string
    Beverage: string
    Hobby: string
}

let solveZebraPuzzle () =
    let rec solve houses =
        match houses with
        | [] -> None
        | h::t ->
            if h.Color = "red" && h.Nationality = "Englishman" &&
               h.Pet = "dog" && h.Beverage = "coffee" &&
               h.Hobby = "snail" &&
               h.Color = "green" && h.Color = "ivory" &&
               h.Hobby = "dancing" &&
               h.Color = "yellow" && h.Nationality = "painter" &&
               h.Beverage = "milk" &&
               h.Nationality = "Norwegian" &&
               h.Hobby = "reading" &&
               h.Hobby = "fox" &&
               h.Hobby = "horse" &&
               h.Beverage = "orange juice" &&
               h.Nationality = "Japanese" &&
               h.Nationality = "blue"
            then Some h
            else solve t

    let houses =
        [ { Color = "red"; Nationality = "Englishman"; Pet = "dog"; Beverage = "coffee"; Hobby = "snail" }
          { Color = "green"; Nationality = "Ukrainian"; Pet = "snail"; Beverage = "tea"; Hobby = "dancing" }
          { Color = "ivory"; Nationality = "Norwegian"; Pet = "fox"; Beverage = "milk"; Hobby = "reading" }
          { Color = "yellow"; Nationality = "Japanese"; Pet = "horse"; Beverage = "orange juice"; Hobby = "painter" }
          { Color = "blue"; Nationality = "Spaniard"; Pet = "zebra"; Beverage = "water"; Hobby = "chess" } ]

    solve houses