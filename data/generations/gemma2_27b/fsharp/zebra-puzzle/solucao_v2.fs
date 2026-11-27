module ZebraPuzzle =

    type House = {
        Nationality: string
        Color: string
        Pet: string
        Drink: string
        Hobby: string
    }

    let solve() =
        let houses = Array.init 5 (fun _ -> { Nationality = ""; Color = ""; Pet = ""; Drink = ""; Hobby = "" })

        // Constraints from the puzzle
        houses.[0].Nationality <- "Norwegian"
        houses.[2].Drink <- "Milk"

        // ... (Add more constraints based on the puzzle statements)

        // ... (Implement logic to deduce the remaining information)

        // Return the answers
        let waterDrinker = houses |> Array.find (fun h -> h.Drink = "Water") |> fun h -> h.Nationality
        let zebraOwner = houses |> Array.find (fun h -> h.Pet = "Zebra") |> fun h -> h.Nationality

        (waterDrinker, zebraOwner)