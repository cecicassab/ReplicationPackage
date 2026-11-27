module ZebraPuzzle =

    type House = {
        Color: string
        Nationality: string
        Pet: string
        Drink: string
        Hobby: string
    }

    let solve () =
        let houses = Array.init 5 (fun _ -> { Color = ""; Nationality = ""; Pet = ""; Drink = ""; Hobby = "" })

        // Constraints from the puzzle
        let constraints = [
            (fun h -> h.[0].Color <- "Red" && h.[0].Nationality <- "Englishman"),
            (fun h -> h.[0].Nationality <- "Spaniard" && h.[0].Pet <- "Dog"),
            (fun h -> h.[1].Color <- "Green" && h.[1].Drink <- "Coffee"),
            (fun h -> h.[2].Nationality <- "Ukrainian" && h.[2].Drink <- "Tea"),
            (fun h -> h.[0].Color <- "Yellow" && h.[0].Hobby <- "Painting"),
            (fun h -> h.[2].Drink <- "Milk"),
            (fun h -> h.[0].Nationality <- "Norwegian"),
            (fun h -> h.[3].Nationality <- "Japanese" && h.[3].Hobby <- "Chess"),
            (fun h -> h.[1].Color <- "Ivory"),
            (fun h -> h.[0].Color <- "Blue"),
            (fun h -> h.[1].Pet <- "Snail" && h.[1].Hobby <- "Dancing"),
            (fun h -> h.[2].Pet <- "Fox"),
            (fun h -> h.[3].Pet <- "Horse"),
            (fun h -> h.[4].Drink <- "Orange Juice" && h.[4].Hobby <- "Football")
        ]

        // Apply constraints
        for constraint in constraints do
            constraint houses

        // Find the resident who drinks water
        let waterDrinker = houses |> Array.find (fun h -> h.Drink = "")

        // Find the owner of the zebra
        let zebraOwner = houses |> Array.find (fun h -> h.Pet = "Zebra")

        // Return the results
        (waterDrinker.Nationality, zebraOwner.Nationality)