module ZebraPuzzle

let solveZebraPuzzle() =
    // Define the house colors
    let colors = ["blue"; "green"; "ivory"; "orange"; "red"]

    // Define the nationalities
    let nationalities = ["english"; "norwegian"; "spanish"; "ukrainian"; "japanese"]

    // Define the pets
    let pets = ["cat"; "dog"; "fox"; "horse"; "snail"]

    // Define the drinks
    let drinks = ["coffee"; "milk"; "tea"; "water"; "orange juice"]

    // Define the hobbies
    let hobbies = ["chess"; "dancing"; "football"; "reading"; "painting"]

    // Define the possible residents
    let residents =
        [for color in colors do
            for nationality in nationalities do
                for pet in pets do
                    for drink in drinks do
                        for hobby in hobbies do
                            yield { Color = color; Nationality = nationality; Pet = pet; Drink = drink; Hobby = hobby }
        ]

    // Filter the residents based on the given statements
    let filteredResidents =
        residents
        |> List.filter (fun r -> r.Color = "red" && r.Nationality = "english")
        |> List.filter (fun r -> r.Pet = "dog" && r.Nationality = "spanish")
        |> List.filter (fun r -> r.Drink = "coffee" && r.Color = "green")
        |> List.filter (fun r -> r.Drink = "tea" && r.Nationality = "ukrainian")
        |> List.filter (fun r -> r.Color = "green" && r.Drink = "coffee" && r.Color = "ivory")
        |> List.filter (fun r -> r.Hobby = "dancing" && r.Pet = "snail")
        |> List.filter (fun r -> r.Color = "yellow" && r.Hobby = "painting")
        |> List.filter (fun r -> r.Drink = "milk" && r.Color = "middle")
        |> List.filter (fun r -> r.Nationality = "norwegian" && r.Color = "first")
        |> List.filter (fun r -> r.Hobby = "reading" && r.Pet = "fox")
        |> List.filter (fun r -> r.Hobby = "painting" && r.Color = "horse")
        |> List.filter (fun r -> r.Drink = "orange juice" && r.Hobby = "football")
        |> List.filter (fun r -> r.Nationality = "japanese" && r.Hobby = "chess")
        |> List.filter (fun r -> r.Nationality = "norwegian" && r.Color = "blue")

    // Print the filtered residents
    filteredResidents
    |> List.iter (fun r -> printfn "The %s drinks %s and owns a %s. The %s lives in the %s house." r.Nationality r.Drink r.Pet r.Hobby r.Color)