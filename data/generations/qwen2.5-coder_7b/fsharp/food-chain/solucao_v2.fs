module FoodChain

let recite start stop: string list =
    let animals = ["fly"; "spider"; "bird"; "cat"; "dog"; "goat"; "cow"; "horse"]
    let actions = [
        "I don't know why she swallowed the fly. Perhaps she'll die."
        "It wriggled and jiggled and tickled inside her."
        "How absurd to swallow a bird!"
        "Imagine that, to swallow a cat!"
        "What a hog, to swallow a dog!"
        "Just opened her throat and swallowed a goat!"
        "I don't know how she swallowed a cow!"
        "She's dead, of course!"
    ]
    let rec buildLyrics acc index =
        if index < start then acc
        else
            let animal = animals.[index - 1]
            let action = actions.[index - 1]
            let lyrics =
                match index with
                | 1 -> $"I know an old lady who swallowed a {animal}. {action}"
                | _ -> 
                    let prevAnimal = animals.[index - 2]
                    let prevAction = actions.[index - 2]
                    $"I know an old lady who swallowed a {animal}. {action}\n" +
                    $"She swallowed the {animal} to catch the {prevAnimal} that {prevAction}\n" +
                    (if index > 2 then $"She swallowed the {prevAnimal} to catch the {animals.[index - 3]} that {actions.[index - 3]}" else "") +
                    "\n" +
                    "I don't know why she swallowed the fly. Perhaps she'll die."
            buildLyrics (lyrics :: acc) (index - 1)
    buildLyrics [] (stop + 1) |> List.rev