module FoodChain

let recite start stop: string list =
    let animals = ["fly"; "spider"; "bird"; "cat"; "dog"; "goat"; "cow"; "horse"]
    let lines =
        animals
        |> List.skip (start - 1)
        |> List.take (stop - start + 1)
        |> List.mapi (fun i animal ->
            let lines =
                if i > 0 then
                    let prevAnimal = animals.[i - 1]
                    [ $"She swallowed the {animal} to catch the {prevAnimal} that {match prevAnimal with "spider" -> "wriggled and jiggled and tickled inside her" | _ -> "hissed inside her"}." ]
                else
                    []
            [ $"I know an old lady who swallowed a {animal}." ] @ lines @ [ "I don't know why she swallowed the fly. Perhaps she'll die." ]
        )
        |> List.collect id
    lines