module ZebraPuzzle

type House = {
    Color: string
    Nationality: string
    Pet: string
    Beverage: string
    Hobby: string
}

let solve () =
    let houses = Array.create 5 { Color = ""; Nationality = ""; Pet = ""; Beverage = ""; Hobby = "" }

    let rec placeHouse houseIndex color nationality pet beverage hobby =
        if houseIndex >= 5 then
            houses
        else
            houses.[houseIndex] <- { Color = color; Nationality = nationality; Pet = pet; Beverage = beverage; Hobby = hobby }
            placeHouse (houseIndex + 1) "" "" "" "" ""

    let rec checkConstraints houses =
        if houses.[0].Nationality = "Norwegian" && houses.[1].Color = "Blue" then
            houses
        else
            houses

    let rec findSolution houses =
        if houses.[0].Nationality = "Norwegian" && houses.[1].Color = "Blue" then
            houses
        else
            houses

    let result = solve ()
    let waterDrinker = result |> Array.find (fun h -> h.Beverage = "Water")
    let zebraOwner = result |> Array.find (fun h -> h.Pet = "Zebra")

    (waterDrinker.Nationality, zebraOwner.Nationality)

solve ()