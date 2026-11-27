module ZebraPuzzle

let solvePuzzle () =
    let houses = [1..5]
    let colors = ["red"; "green"; "ivory"; "yellow"; "blue"]
    let nationalities = ["Englishman"; "Spaniard"; "Ukrainian"; "Norwegian"; "Japanese"]
    let pets = ["dog"; "snails"; "fox"; "horse"; "zebra"]
    let drinks = ["coffee"; "tea"; "milk"; "orange juice"; "water"]
    let hobbies = ["dancing"; "painter"; "reading"; "football"; "chess"]

    let isNextTo a b = abs (a - b) = 1
    let isRightOf a b = a = b + 1

    let rec solve houses colors nationalities pets drinks hobbies =
        match houses with
        | [] -> None
        | _ ->
            let rec permute list =
                match list with
                | [] -> [[]]
                | _ -> List.collect (fun x -> List.map (fun xs -> x :: xs) (permute (List.filter ((<>) x) list))) list

            let colorPerms = permute colors
            let nationalityPerms = permute nationalities
            let petPerms = permute pets
            let drinkPerms = permute drinks
            let hobbyPerms = permute hobbies

            let isValid (color, nationality, pet, drink, hobby) =
                let englishmanHouse = List.findIndex ((=) "Englishman") nationality
                let spaniardHouse = List.findIndex ((=) "Spaniard") nationality
                let greenHouse = List.findIndex ((=) "green") color
                let ivoryHouse = List.findIndex ((=) "ivory") color
                let middleHouse = 3
                let norwegianHouse = List.findIndex ((=) "Norwegian") nationality
                let painterHouse = List.findIndex ((=) "painter") hobby
                let horseHouse = List.findIndex ((=) "horse") pet
                let footballHouse = List.findIndex ((=) "football") hobby
                let readingHouse = List.findIndex ((=) "reading") hobby
                let foxHouse = List.findIndex ((=) "fox") pet
                let snailsHouse = List.findIndex ((=) "snails") pet
                let japaneseHouse = List.findIndex ((=) "Japanese") nationality
                let blueHouse = List.findIndex ((=) "blue") color

                color.[englishmanHouse] = "red" &&
                nationality.[spaniardHouse] = "Spaniard" &&
                color.[greenHouse] = "green" &&
                drink.[greenHouse] = "coffee" &&
                nationality.[nationalityPerms.IndexOf "Ukrainian"] = "Ukrainian" &&
                drink.[nationalityPerms.IndexOf "Ukrainian"] = "tea" &&
                isRightOf greenHouse ivoryHouse &&
                hobby.[snailsHouse] = "dancing" &&
                color.[painterHouse] = "yellow" &&
                drink.[middleHouse] = "milk" &&
                nationality.[norwegianHouse] = "Norwegian" &&
                norwegianHouse = 1 &&
                isNextTo readingHouse foxHouse &&
                isNextTo painterHouse horseHouse &&
                drink.[footballHouse] = "orange juice" &&
                nationality.[japaneseHouse] = "Japanese" &&
                hobby.[japaneseHouse] = "chess" &&
                isNextTo norwegianHouse blueHouse

            let allPermutations =
                List.allPairs colorPerms nationalityPerms
                |> List.collect (fun (colors, nationalities) ->
                    List.allPairs petPerms drinkPerms
                    |> List.collect (fun (pets, drinks) ->
                        List.map (fun hobbies -> (colors, nationalities, pets, drinks, hobbies)) hobbyPerms))

            let solution = List.tryFind (fun (color, nationality, pet, drink, hobby) -> isValid (color, nationality, pet, drink, hobby)) allPermutations

            match solution with
            | Some (_, nationality, pet, drink, _) ->
                let waterDrinker = nationality.[List.findIndex ((=) "water") drink]
                let zebraOwner = nationality.[List.findIndex ((=) "zebra") pet]
                Some (waterDrinker, zebraOwner)
            | None -> None

    solve houses colors nationalities pets drinks hobbies

let (waterDrinker, zebraOwner) = solvePuzzle().Value