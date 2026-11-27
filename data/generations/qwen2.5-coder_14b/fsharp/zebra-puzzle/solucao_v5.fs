module ZebraPuzzle

type House = {
    Color: string
    Nationality: string
    Pet: string
    Beverage: string
    Hobby: string
}

let solve () =
    let houses = Array.init 5 (fun _ -> { Color = ""; Nationality = ""; Pet = ""; Beverage = ""; Hobby = "" })

    let rec place (houses: House[]) (attribute: string) (value: string) =
        match Array.tryFindIndex (fun h -> h.Color = "" && h.Nationality = "" && h.Pet = "" && h.Beverage = "" && h.Hobby = "") houses with
        | Some index ->
            houses.[index] <- { Color = if attribute = "Color" then value else houses.[index].Color
                                Nationality = if attribute = "Nationality" then value else houses.[index].Nationality
                                Pet = if attribute = "Pet" then value else houses.[index].Pet
                                Beverage = if attribute = "Beverage" then value else houses.[index].Beverage
                                Hobby = if attribute = "Hobby" then value else houses.[index].Hobby }
            houses
        | None -> houses

    let rec solvePuzzle houses =
        if houses |> Array.forall (fun h -> h.Color <> "" && h.Nationality <> "" && h.Pet <> "" && h.Beverage <> "" && h.Hobby <> "") then
            houses
        else
            let rec tryPlace attribute value houses =
                match Array.tryFindIndex (fun h -> h.Color = "" && h.Nationality = "" && h.Pet = "" && h.Beverage = "" && h.Hobby = "") houses with
                | Some index ->
                    let newHouses = Array.copy houses
                    newHouses.[index] <- { Color = if attribute = "Color" then value else newHouses.[index].Color
                                          Nationality = if attribute = "Nationality" then value else newHouses.[index].Nationality
                                          Pet = if attribute = "Pet" then value else newHouses.[index].Pet
                                          Beverage = if attribute = "Beverage" then value else newHouses.[index].Beverage
                                          Hobby = if attribute = "Hobby" then value else newHouses.[index].Hobby }
                    solvePuzzle newHouses
                | None -> houses

            let rec tryAttribute attribute values houses =
                match values with
                | [] -> houses
                | value :: rest ->
                    let newHouses = tryPlace attribute value houses
                    if newHouses |> Array.forall (fun h -> h.Color <> "" && h.Nationality <> "" && h.Pet <> "" && h.Beverage <> "" && h.Hobby <> "") then
                        newHouses
                    else
                        tryAttribute attribute rest houses

            let colors = ["red"; "green"; "ivory"; "yellow"; "blue"]
            let nationalities = ["Englishman"; "Spaniard"; "Ukrainian"; "Norwegian"; "Japanese"]
            let pets = ["dog"; "snail"; "fox"; "horse"; "zebra"]
            let beverages = ["coffee"; "tea"; "milk"; "orange juice"; "water"]
            let hobbies = ["dancing"; "painting"; "reading"; "football"; "chess"]

            let houses = tryAttribute "Color" colors houses
            let houses = tryAttribute "Nationality" nationalities houses
            let houses = tryAttribute "Pet" pets houses
            let houses = tryAttribute "Beverage" beverages houses
            let houses = tryAttribute "Hobby" hobbies houses

            houses

    let houses = solvePuzzle houses

    let waterDrinker = houses |> Array.find (fun h -> h.Beverage = "water").Nationality
    let zebraOwner = houses |> Array.find (fun h -> h.Pet = "zebra").Nationality

    (waterDrinker, zebraOwner)