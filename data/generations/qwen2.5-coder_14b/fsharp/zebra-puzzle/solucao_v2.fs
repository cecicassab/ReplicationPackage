module ZebraPuzzle

type House = {
    Color: string
    Nationality: string
    Pet: string
    Beverage: string
    Hobby: string
}

let solve () =
    let colors = ["red"; "green"; "ivory"; "yellow"; "blue"]
    let nationalities = ["Englishman"; "Spaniard"; "Ukrainian"; "Norwegian"; "Japanese"]
    let pets = ["dog"; "snail"; "fox"; "horse"; "zebra"]
    let beverages = ["coffee"; "tea"; "milk"; "orange juice"; "water"]
    let hobbies = ["dancing"; "painting"; "reading"; "football"; "chess"]

    let isSolution houses =
        let houseByProperty prop value = houses |> List.find (fun h -> h.prop = value)
        let houseByIndex index = houses.[index]

        // Rule 2
        houseByProperty Nationality "Englishman" |> fun h -> h.Color = "red" &&
        // Rule 3
        houseByProperty Pet "dog" |> fun h -> h.Nationality = "Spaniard" &&
        // Rule 4
        houseByProperty Beverage "coffee" |> fun h -> h.Color = "green" &&
        // Rule 5
        houseByProperty Beverage "tea" |> fun h -> h.Nationality = "Ukrainian" &&
        // Rule 6
        let greenHouseIndex = houses |> List.findIndex (fun h -> h.Color = "green")
        let ivoryHouseIndex = houses |> List.findIndex (fun h -> h.Color = "ivory")
        greenHouseIndex = ivoryHouseIndex + 1 &&
        // Rule 7
        houseByProperty Hobby "dancing" |> fun h -> h.Pet = "snail" &&
        // Rule 8
        houseByProperty Hobby "painting" |> fun h -> h.Color = "yellow" &&
        // Rule 9
        houseByIndex 2 |> fun h -> h.Beverage = "milk" &&
        // Rule 10
        houseByProperty Nationality "Norwegian" |> fun h -> h.Color = "blue" &&
        // Rule 11
        let readingHouseIndex = houses |> List.findIndex (fun h -> h.Hobby = "reading")
        let foxHouseIndex = houses |> List.findIndex (fun h -> h.Pet = "fox")
        abs (readingHouseIndex - foxHouseIndex) = 1 &&
        // Rule 12
        let painterHouseIndex = houses |> List.findIndex (fun h -> h.Hobby = "painting")
        let horseHouseIndex = houses |> List.findIndex (fun h -> h.Pet = "horse")
        abs (painterHouseIndex - horseHouseIndex) = 1 &&
        // Rule 13
        houseByProperty Hobby "football" |> fun h -> h.Beverage = "orange juice" &&
        // Rule 14
        houseByProperty Hobby "chess" |> fun h -> h.Nationality = "Japanese" &&
        // Rule 15
        let norwegianHouseIndex = houses |> List.findIndex (fun h -> h.Nationality = "Norwegian")
        let blueHouseIndex = houses |> List.findIndex (fun h -> h.Color = "blue")
        abs (norwegianHouseIndex - blueHouseIndex) = 1

    let allPermutations list =
        let rec permute acc xs =
            match xs with
            | [] -> [acc]
            | x::xs' -> List.collect (fun ys -> permute (x::acc) ys) (List.permutations xs')
        permute [] list

    let allHousesPermutations =
        allPermutations colors
        |> List.collect (fun colors ->
            allPermutations nationalities
            |> List.collect (fun nationalities ->
                allPermutations pets
                |> List.collect (fun pets ->
                    allPermutations beverages
                    |> List.collect (fun beverages ->
                        allPermutations hobbies
                        |> List.map (fun hobbies ->
                            List.zip5 colors nationalities pets beverages hobbies
                            |> List.map (fun (color, nationality, pet, beverage, hobby) ->
                                { Color = color; Nationality = nationality; Pet = pet; Beverage = beverage; Hobby = hobby }
                            )
                        )
                    )
                )
            )
        )

    let solution = allHousesPermutations |> List.find isSolution

    let waterDrinker = solution |> List.find (fun h -> h.Beverage = "water") |> fun h -> h.Nationality
    let zebraOwner = solution |> List.find (fun h -> h.Pet = "zebra") |> fun h -> h.Nationality

    (waterDrinker, zebraOwner)

let whoDrinksWater, whoOwnsZebra = solve ()