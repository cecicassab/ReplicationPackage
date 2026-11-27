module FoodChain

let private animals = [
    ("fly", "")
    ("spider", "It wriggled and jiggled and tickled inside her.")
    ("bird", "How absurd to swallow a bird!")
    ("cat", "Imagine that, to swallow a cat!")
    ("dog", "What a hog, to swallow a dog!")
    ("goat", "Just opened her throat and swallowed a goat!")
    ("cow", "I don't know how she swallowed a cow!")
    ("horse", "She's dead, of course!")
]

let private swallowedPhrases = [
    "I don't know why she swallowed the fly. Perhaps she'll die."
    "She swallowed the %s to catch the %s%s."
]

let private getSwallowedPhrase index animal description =
    if index = 0 then
        List.head swallowedPhrases
    else
        sprintf (List.item 1 swallowedPhrases) animal (fst animals.[index - 1]) description

let private generateStanza index =
    let animal, description = animals.[index]
    let rec generateLines i acc =
        if i < 0 then
            acc
        else
            let line =
                if i = index then
                    sprintf "I know an old lady who swallowed a %s.%s" animal (if description = "" then "" else " " + description)
                else
                    getSwallowedPhrase i (fst animals.[i]) (snd animals.[i])
            generateLines (i - 1) (line :: acc)
    generateLines index []

let recite start stop =
    [start .. stop]
    |> List.collect (fun i -> generateStanza i @ (if i = List.length animals - 1 then [] else [""]))