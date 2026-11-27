module FoodChain

let recite start stop: string list =
    let animals = [
        "fly", "I don't know why she swallowed the fly. Perhaps she'll die."
        "spider", "It wriggled and jiggled and tickled inside her."
        "bird", "How absurd to swallow a bird!"
        "cat", "Imagine that, to swallow a cat!"
        "dog", "What a hog, to swallow a dog!"
        "goat", "Just opened her throat and swallowed a goat!"
        "cow", "I don't know how she swallowed a cow!"
        "horse", "She's dead, of course!"
    ]

    let rec buildVerse n acc =
        match n with
        | 1 -> 
            let flyLine = snd (List.find (fun (animal, _) -> animal = "fly") animals)
            acc @ [flyLine]
        | _ ->
            let currentAnimal, currentLine = List.find (fun (animal, _) -> fst (List.item (n-1) animals) = animal) animals
            let rec buildChain acc i =
                if i = 1 then
                    let flyLine = snd (List.find (fun (animal, _) -> animal = "fly") animals)
                    acc @ [flyLine]
                else
                    let prevAnimal, prevLine = List.item (i-2) animals
                    buildChain (acc @ [sprintf "She swallowed the %s to catch the %s that %s" currentAnimal prevAnimal prevLine]) (i-1)
            buildChain [currentLine] n

    let verses = [for i in start .. stop -> buildVerse i []]
    List.concat verses