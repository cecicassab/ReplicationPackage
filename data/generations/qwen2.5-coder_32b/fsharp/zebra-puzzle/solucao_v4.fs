module ZebraPuzzle

let rec permutations = function
    | [] -> [[]]
    | xs -> List.collect (fun x -> List.map (fun p -> x :: p) (permutations (List.filter ((<>) x) xs))) xs

let solve () =
    let houses = [1; 2; 3; 4; 5]
    let colors = ["red"; "green"; "ivory"; "yellow"; "blue"]
    let nationalities = ["Englishman"; "Spaniard"; "Ukrainian"; "Norwegian"; "Japanese"]
    let pets = ["dog"; "snails"; "fox"; "horse"; "zebra"]
    let drinks = ["coffee"; "tea"; "milk"; "orange juice"; "water"]
    let hobbies = ["dancing"; "painter"; "reading"; "football"; "chess"]

    let isSolution (color, nationality, pet, drink, hobby) =
        let (c1, c2, c3, c4, c5) = color
        let (n1, n2, n3, n4, n5) = nationality
        let (p1, p2, p3, p4, p5) = pet
        let (d1, d2, d3, d4, d5) = drink
        let (h1, h2, h3, h4, h5) = hobby

        n1 = "Norwegian" &&
        c1 = "red" &&
        n2 = "Spaniard" &&
        p2 = "dog" &&
        c3 = "green" &&
        d3 = "coffee" &&
        n4 = "Ukrainian" &&
        d4 = "tea" &&
        c3 = "green" &&
        c2 = "ivory" &&
        h2 = "dancing" &&
        c4 = "yellow" &&
        h4 = "painter" &&
        d3 = "milk" &&
        n1 = "Norwegian" &&
        abs (List.findIndex ((=) "blue") color - List.findIndex ((=) "Norwegian") nationality) = 1 &&
        abs (List.findIndex ((=) "reading") hobby - List.findIndex ((=) "fox") pet) = 1 &&
        abs (List.findIndex ((=) "painter") hobby - List.findIndex ((=) "horse") pet) = 1 &&
        h3 = "football" &&
        d3 = "orange juice" &&
        n5 = "Japanese" &&
        h5 = "chess"

    let solutions = 
        permutations colors
        |> List.collect (fun color -> 
            permutations nationalities
            |> List.collect (fun nationality -> 
                permutations pets
                |> List.collect (fun pet -> 
                    permutations drinks
                    |> List.collect (fun drink -> 
                        permutations hobbies
                        |> List.filter (fun hobby -> isSolution (color, nationality, pet, drink, hobby)))))

    let solution = List.head solutions
    let (_, nationality, pet, drink, _) = solution
    let waterDrinker = List.nth nationality (List.findIndex ((=) "water") drink)
    let zebraOwner = List.nth nationality (List.findIndex ((=) "zebra") pet)

    (waterDrinker, zebraOwner)