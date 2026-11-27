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
            "I don't know why she swallowed the %s. Perhaps she'll die.\n"
        |]
    let rec buildVerse i =
        if i < start then []
        elif i > stop then []
        else
            let currentAnimal = animals.[i - 1]
            let previousAnimal = if i > 1 then animals.[i - 2] else ""
            let actions =
                match previousAnimal with
                | "spider" -> "wriggled and jiggled and tickled"
                | _ -> ""
            let verse =
                sprintf (verses.[(i - start) % verses.Length]) currentAnimal actions previousAnimal previousAnimal currentAnimal previousAnimal
            verse :: buildVerse (i - 1)

    buildVerse stop |> List.rev