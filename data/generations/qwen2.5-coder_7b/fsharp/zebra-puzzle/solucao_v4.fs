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
            if h.Nationality = "Englishman" && h.Color = "Red" &&
               h.Pet = "Dog" && h.Beverage = "Coffee" &&
               h.Hobby = "Dancing" &&
               h.Color = "Green" && t |> List.head.Color = "Ivory" &&
               t |> List.head.Hobby = "Reading" &&
               t |> List.head.Pet = "Fox" &&
               t |> List.head.Color = "Yellow" && t |> List.head.Hobby = "Painting" &&
               t |> List.head.Beverage = "Milk" &&
               t |> List.head.Nationality = "Norwegian" &&
               t |> List.head.Hobby = "Football" &&
               t |> List.head.Beverage = "Orange Juice" &&
               t |> List.head.Nationality = "Japanese" &&
               t |> List.head.Hobby = "Chess" &&
               t |> List.head.Color = "Blue" then
                Some (h.Beverage, t |> List.head.Pet)
            else
                solve t

    let houses = [
        { Color = "Red"; Nationality = "Englishman"; Pet = "Dog"; Beverage = "Coffee"; Hobby = "Dancing" }
        { Color = "Green"; Nationality = "Ukrainian"; Pet = "Snail"; Beverage = "Tea"; Hobby = "Reading" }
        { Color = "Ivory"; Nationality = "Norwegian"; Pet = "Fox"; Beverage = "Milk"; Hobby = "Football" }
        { Color = "Yellow"; Nationality = "Japanese"; Pet = "Horse"; Beverage = "Orange Juice"; Hobby = "Chess" }
        { Color = "Blue"; Nationality = "Spaniard"; Pet = "Zebra"; Beverage = "Water"; Hobby = "Painting" }
    ]

    solve houses