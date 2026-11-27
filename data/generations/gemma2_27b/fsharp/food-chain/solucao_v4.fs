module FoodChain

let recite start stop: string list =
    let animals = ["fly"; "spider"; "bird"; "cat"; "dog"; "goat"; "cow"; "horse"]
    let verses = 
        [|
            "I know an old lady who swallowed a %s.\n"
            "I don't know why she swallowed the %s. Perhaps she'll die.\n"
            "I know an old lady who swallowed a %s.\nIt %s and %s and %s inside her.\n"
            "She swallowed the %s to catch the %s.\n"
        |]
    let rec buildVerse i =
        if i < start then []
        elif i > stop then []
        else
            let currentAnimal = animals.[i - 1]
            let prevAnimal = if i > 1 then animals.[i - 2] else ""
            let verse =
                if i = 1 then
                    sprintf verses.[0] currentAnimal
                else
                    let action =
                        match prevAnimal with
                        | "spider" -> "wriggled and jiggled and tickled"
                        | _ -> "absurd to swallow a "
                    sprintf (verses.[2] + verses.[1] + verses.[3]) currentAnimal action prevAnimal prevAnimal
            verse :: buildVerse (i - 1)

    buildVerse (List.length animals)