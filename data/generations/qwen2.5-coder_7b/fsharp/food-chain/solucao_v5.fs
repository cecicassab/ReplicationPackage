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
    let rec buildLyrics acc i =
        if i < start then acc
        else
            let animal = animals.[i - 1]
            let action = actions.[i - 1]
            let lyrics =
                if i > 1 then
                    let prevAnimal = animals.[i - 2]
                    let prevAction = actions.[i - 2]
                    $"She swallowed the {animal} to catch the {prevAnimal} that {prevAction}"
                else
                    $"I know an old lady who swallowed a {animal}"
            buildLyrics (lyrics :: acc) (i - 1)
    buildLyrics [] (stop + 1)
    |> List.rev