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
        let (red, green, ivory, yellow, blue) = (fst >> List.find (fun (_, c) -> c = "red")) color, (fst >> List.find (fun (_, c) -> c = "green")) color, (fst >> List.find (fun (_, c) -> c = "ivory")) color, (fst >> List.find (fun (_, c) -> c = "yellow")) color, (fst >> List.find (fun (_, c) -> c = "blue")) color
        let (englishman, spaniard, ukrainian, norwegian, japanese) = (fst >> List.find (fun (_, n) -> n = "Englishman")) nationality, (fst >> List.find (fun (_, n) -> n = "Spaniard")) nationality, (fst >> List.find (fun (_, n) -> n = "Ukrainian")) nationality, (fst >> List.find (fun (_, n) -> n = "Norwegian")) nationality, (fst >> List.find (fun (_, n) -> n = "Japanese")) nationality
        let (dog, snails, fox, horse, zebra) = (fst >> List.find (fun (_, p) -> p = "dog")) pet, (fst >> List.find (fun (_, p) -> p = "snails")) pet, (fst >> List.find (fun (_, p) -> p = "fox")) pet, (fst >> List.find (fun (_, p) -> p = "horse")) pet, (fst >> List.find (fun (_, p) -> p = "zebra")) pet
        let (coffee, tea, milk, orangeJuice, water) = (fst >> List.find (fun (_, d) -> d = "coffee")) drink, (fst >> List.find (fun (_, d) -> d = "tea")) drink, (fst >> List.find (fun (_, d) -> d = "milk")) drink, (fst >> List.find (fun (_, d) -> d = "orange juice")) drink, (fst >> List.find (fun (_, d) -> d = "water")) drink
        let (dancing, painter, reading, football, chess) = (fst >> List.find (fun (_, h) -> h = "dancing")) hobby, (fst >> List.find (fun (_, h) -> h = "painter")) hobby, (fst >> List.find (fun (_, h) -> h = "reading")) hobby, (fst >> List.find (fun (_, h) -> h = "football")) hobby, (fst >> List.find (fun (_, h) -> h = "chess")) hobby

        englishman = red &&
        spaniard = dog &&
        green = coffee &&
        ukrainian = tea &&
        green = ivory + 1 &&
        snails = dancing &&
        yellow = painter &&
        milk = 3 &&
        norwegian = 1 &&
        abs (reading - fox) = 1 &&
        abs (painter - horse) = 1 &&
        football = orangeJuice &&
        japanese = chess &&
        abs (norwegian - blue) = 1

    let solutions = 
        permutations colors
        |> List.collect (fun c -> permutations nationalities |> List.map (fun n -> List.zip c n))
        |> List.collect (fun cn -> permutations pets |> List.map (fun p -> List.zip3 (fst >> fst) (fst >> snd) p cn))
        |> List.collect (fun cnp -> permutations drinks |> List.map (fun d -> List.zip4 (fst >> fst >> fst) (fst >> snd >> snd) (fst >> snd >> snd) d cnp))
        |> List.collect (fun cnpd -> permutations hobbies |> List.map (fun h -> List.zip5 (fst >> fst >> fst >> fst) (fst >> snd >> snd >> snd) (fst >> snd >> snd >> snd) (fst >> snd >> snd >> snd) h cnpd))
        |> List.filter isSolution

    let solution = List.head solutions
    let waterDrinker = snd >> List.find (fun (_, d) -> d = "water") solution
    let zebraOwner = snd >> List.find (fun (_, p) -> p = "zebra") solution

    (waterDrinker, zebraOwner)