module ZebraPuzzle

let solvePuzzle () =
    let houses = [1; 2; 3; 4; 5]
    let colors = ["red"; "green"; "ivory"; "yellow"; "blue"]
    let nationalities = ["Englishman"; "Spaniard"; "Ukrainian"; "Norwegian"; "Japanese"]
    let pets = ["dog"; "snails"; "fox"; "horse"; "zebra"]
    let drinks = ["coffee"; "tea"; "milk"; "orange juice"; "water"]
    let hobbies = ["dancing"; "painter"; "reading"; "football"; "chess"]

    let isSolution (colorMap, nationalityMap, petMap, drinkMap, hobbyMap) =
        let houseOf nationality = List.find (fun h -> nationalityMap.[h] = nationality) houses
        let houseOfColor color = List.find (fun h -> colorMap.[h] = color) houses
        let houseOfPet pet = List.find (fun h -> petMap.[h] = pet) houses
        let houseOfDrink drink = List.find (fun h -> drinkMap.[h] = drink) houses
        let houseOfHobby hobby = List.find (fun h -> hobbyMap.[h] = hobby) houses

        let rec nextTo h1 h2 = abs (h1 - h2) = 1

        colorMap.[houseOf "Englishman"] = "red" &&
        petMap.[houseOf "Spaniard"] = "dog" &&
        drinkMap.[houseOfColor "green"] = "coffee" &&
        drinkMap.[houseOf "Ukrainian"] = "tea" &&
        houseOfColor "green" = houseOfColor "ivory" + 1 &&
        hobbyMap.[houseOfPet "snails"] = "dancing" &&
        hobbyMap.[houseOfColor "yellow"] = "painter" &&
        drinkMap.[3] = "milk" &&
        houseOf "Norwegian" = 1 &&
        nextTo (houseOfHobby "reading") (houseOfPet "fox") &&
        nextTo (houseOfHobby "painter") (houseOfPet "horse") &&
        drinkMap.[houseOfHobby "football"] = "orange juice" &&
        hobbyMap.[houseOf "Japanese"] = "chess" &&
        nextTo (houseOf "Norwegian") (houseOfColor "blue")

    let rec permutations lst =
        match lst with
        | [] -> [[]]
        | _ -> List.collect (fun x -> List.map (fun xs -> x :: xs) (permutations (List.filter ((<>) x) lst))) lst

    let allPermutations = permutations houses

    let solutions =
        allPermutations
        |> List.collect (fun colors ->
            allPermutations
            |> List.collect (fun nationalities ->
                allPermutations
                |> List.collect (fun pets ->
                    allPermutations
                    |> List.collect (fun drinks ->
                        allPermutations
                        |> List.map (fun hobbies ->
                            let colorMap = Map.ofSeq (List.zip houses colors)
                            let nationalityMap = Map.ofSeq (List.zip houses nationalities)
                            let petMap = Map.ofSeq (List.zip houses pets)
                            let drinkMap = Map.ofSeq (List.zip houses drinks)
                            let hobbyMap = Map.ofSeq (List.zip houses hobbies)
                            (colorMap, nationalityMap, petMap, drinkMap, hobbyMap)))))

    let solution = List.find isSolution solutions

    let houseOf nationality = List.find (fun h -> solution.[1].[h] = nationality) houses
    let drinkOf nationality = solution.[3].[houseOf nationality]
    let petOf nationality = solution.[2].[houseOf nationality]

    (drinkOf "who drinks water", petOf "who owns the zebra")

let () =
    let (waterDrinker, zebraOwner) = solvePuzzle ()
    printfn "The %s drinks water." waterDrinker
    printfn "The %s owns the zebra." zebraOwner