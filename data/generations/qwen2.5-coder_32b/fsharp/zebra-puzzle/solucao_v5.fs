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
            let rec permute lst =
                match lst with
                | [] -> [[]]
                | _ -> List.collect (fun x -> List.map (fun xs -> x :: xs) (permute (List.filter ((<>) x) lst))) lst

            let colorPerms = permute colors
            let nationalityPerms = permute nationalities
            let petPerms = permute pets
            let drinkPerms = permute drinks
            let hobbyPerms = permute hobbies

            let rec checkPermutations colorPerms nationalityPerms petPerms drinkPerms hobbyPerms =
                match colorPerms, nationalityPerms, petPerms, drinkPerms, hobbyPerms with
                | [], _, _, _, _ -> None
                | colorPerm :: colorPermsTail, nationalityPerm :: nationalityPermsTail, petPerm :: petPermsTail, drinkPerm :: drinkPermsTail, hobbyPerm :: hobbyPermsTail ->
                    let houseMap = List.zip houses colorPerm
                    let nationalityMap = List.zip houses nationalityPerm
                    let petMap = List.zip houses petPerm
                    let drinkMap = List.zip houses drinkPerm
                    let hobbyMap = List.zip houses hobbyPerm

                    let englishmanHouse = List.find (fun (h, n) -> n = "Englishman") nationalityMap |> fst
                    let spaniardHouse = List.find (fun (h, n) -> n = "Spaniard") nationalityMap |> fst
                    let greenHouse = List.find (fun (h, c) -> c = "green") houseMap |> fst
                    let ivoryHouse = List.find (fun (h, c) -> c = "ivory") houseMap |> fst
                    let yellowHouse = List.find (fun (h, c) -> c = "yellow") houseMap |> fst
                    let norwegianHouse = List.find (fun (h, n) -> n = "Norwegian") nationalityMap |> fst
                    let japaneseHouse = List.find (fun (h, n) -> n = "Japanese") nationalityMap |> fst
                    let painterHouse = List.find (fun (h, ho) -> ho = "painter") hobbyMap |> fst
                    let footballHouse = List.find (fun (h, ho) -> ho = "football") hobbyMap |> fst
                    let readingHouse = List.find (fun (h, ho) -> ho = "reading") hobbyMap |> fst
                    let dancingHouse = List.find (fun (h, ho) -> ho = "dancing") hobbyMap |> fst
                    let chessHouse = List.find (fun (h, ho) -> ho = "chess") hobbyMap |> fst
                    let dogHouse = List.find (fun (h, p) -> p = "dog") petMap |> fst
                    let snailsHouse = List.find (fun (h, p) -> p = "snails") petMap |> fst
                    let foxHouse = List.find (fun (h, p) -> p = "fox") petMap |> fst
                    let horseHouse = List.find (fun (h, p) -> p = "horse") petMap |> fst
                    let zebraHouse = List.find (fun (h, p) -> p = "zebra") petMap |> fst
                    let coffeeHouse = List.find (fun (h, d) -> d = "coffee") drinkMap |> fst
                    let teaHouse = List.find (fun (h, d) -> d = "tea") drinkMap |> fst
                    let milkHouse = List.find (fun (h, d) -> d = "milk") drinkMap |> fst
                    let orangeJuiceHouse = List.find (fun (h, d) -> d = "orange juice") drinkMap |> fst
                    let waterHouse = List.find (fun (h, d) -> d = "water") drinkMap |> fst

                    if englishmanHouse = List.find (fun (h, c) -> c = "red") houseMap |> fst &&
                       spaniardHouse = dogHouse &&
                       greenHouse = coffeeHouse &&
                       teaHouse = List.find (fun (h, n) -> n = "Ukrainian") nationalityMap |> fst &&
                       isRightOf greenHouse ivoryHouse &&
                       dancingHouse = snailsHouse &&
                       yellowHouse = painterHouse &&
                       milkHouse = 3 &&
                       norwegianHouse = 1 &&
                       isNextTo readingHouse foxHouse &&
                       isNextTo painterHouse horseHouse &&
                       footballHouse = orangeJuiceHouse &&
                       japaneseHouse = chessHouse &&
                       isNextTo norwegianHouse (List.find (fun (h, c) -> c = "blue") houseMap |> fst) then
                        Some (List.find (fun (h, d) -> d = "water") drinkMap |> snd, List.find (fun (h, p) -> p = "zebra") petMap |> snd)
                    else
                        checkPermutations colorPermsTail nationalityPermsTail petPermsTail drinkPermsTail hobbyPermsTail

            checkPermutations colorPerms nationalityPerms petPerms drinkPerms hobbyPerms

    solve houses colors nationalities pets drinks hobbies

let (waterDrinker, zebraOwner) = solvePuzzle () |> Option.get