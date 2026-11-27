module FoodChain

let recite start stop: string list =
    let animals = ["fly"; "spider"; "bird"; "cat"; "dog"; "goat"; "cow"; "horse"]
    let verses = 
        [|
            fun () -> ["I know an old lady who swallowed a " + animals.[0] + "."]
            fun () -> ["I don't know why she swallowed the " + animals.[0] + ". Perhaps she'll die."]
        |]
        |> Array.append (
            Array.init (animals.Length - 1) (fun i ->
                fun () ->
                    let currentAnimal = animals.[i]
                    let previousAnimal = animals.[i - 1]
                    ["I know an old lady who swallowed a " + currentAnimal + "."]
                    @ (match i with
                        | 1 -> ["It wriggled and jiggled and tickled inside her."]
                        | _ -> [])
                    @ ["She swallowed the " + currentAnimal + " to catch the " + previousAnimal + "."]
                    @ verses.[i - 1]()
            )
        )
    let verseIndex = start - 1
    let verseCount = stop - start + 1
    List.concat (Array.take verseCount verses |> Array.map (fun v -> v()))