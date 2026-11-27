module FoodChain

let recite start stop: string list =
    let animals = ["fly"; "spider"; "bird"; "cat"; "dog"; "goat"; "cow"; "horse"]
    let lines =
        animals
        |> List.skip (start - 1)
        |> List.take (stop - start + 1)
        |> List.mapi (fun i animal ->
            let previousAnimals = List.take (i + 1) animals
            let lyrics =
                match i with
                | 0 -> $"I know an old lady who swallowed a {animal}."
                | _ -> $"She swallowed the {animal} to catch the {previousAnimals.[i - 1]} that {String.concat " and " (List.map (fun a -> $"wriggled and jiggled and tickled inside her" |> if a = "fly" then "" else $"wriggled and jiggled and tickled inside her") (List.rev previousAnimals))}."
            lyrics :: (if i > 0 then ["I don't know why she swallowed the fly. Perhaps she'll die."] else [])
        )
        |> List.collect id
    lyrics