module ZebraPuzzle =

    type House = {
        Color: string
        Nationality: string
        Pet: string
        Drink: string
        Hobby: string
    }

    let houses = Array.init 5 (fun _ -> { Color = ""; Nationality = ""; Pet = ""; Drink = ""; Hobby = "" })

    let solve () =
        // Constraints
        houses.[0].Nationality <- "Norwegian"
        houses.[2].Drink <- "Milk"

        // ... (Add more constraints based on the puzzle statements)

        // ... (Implement logic to deduce the remaining information)

        // Return the answers
        let waterDrinker = houses |> Array.find (fun h -> h.Drink = "Water")
        let zebraOwner = houses |> Array.find (fun h -> h.Pet = "Zebra")

        printfn "Water drinker: %s" waterDrinker.Nationality
        printfn "Zebra owner: %s" zebraOwner.Nationality