module FoodChain

let recite start stop: string list =
    let animals = ["fly"; "spider"; "bird"; "cat"; "dog"; "goat"; "cow"; "horse"]
    let verses =
        [|
            "I know an old lady who swallowed a %s.\n"
            "I don't know why she swallowed the %s. Perhaps she'll die.\n"
            "I know an old lady who swallowed a %s.\n"
            "It %s and %s and %s inside her.\n"
            "She swallowed the %s to catch the %s.\n"
        |]
    let rec buildVerse i =
        if i < start then []
        elif i > stop then []
        else
            let currentAnimal = animals.[i - 1]
            let prevAnimal = if i > 1 then animals.[i - 2] else ""
            let verseParts =
                match i with
                | 1 -> [| sprintf verses.[0] currentAnimal; sprintf verses.[1] currentAnimal |]
                | _ ->
                    [|
                        sprintf verses.[0] currentAnimal
                        sprintf verses.[2] currentAnimal
                        sprintf verses.[3] (match prevAnimal with
                                                | "spider" -> "wriggled and jiggled and tickled"
                                                | _ -> "went down in a flash")
                        sprintf verses.[4] currentAnimal prevAnimal
                    |]
            let restOfVerses = buildVerse (i - 1)
            verseParts @ restOfVerses
    buildVerse stop