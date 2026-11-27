module ZebraPuzzle =

    type House = {
        Color: string
        Nationality: string
        Pet: string
        Drink: string
        Hobby: string
    }

    let solvePuzzle () =
        let houses = Array.init 5 (fun _ -> { Color = ""; Nationality = ""; Pet = ""; Drink = ""; Hobby = "" })

        // Constraints from the puzzle
        houses.[0].Nationality <- "Norwegian"
        houses.[2].Drink <- "Milk"

        // ... (Add more constraints based on the puzzle statements)

        // Use logic and reasoning to fill in the rest of the houses array

        // Return the answers
        let waterDrinker = houses |> Array.find (fun h -> h.Drink = "Water")
        let zebraOwner = houses |> Array.find (fun h -> h.Pet = "Zebra")

        (waterDrinker.Nationality, zebraOwner.Nationality)