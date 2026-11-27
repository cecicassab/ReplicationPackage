module FoodChain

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

let recite start stop =
    let rec buildVerse n acc =
        if n < start then List.rev acc
        else
            let animal, line = animals.[n-1]
            let rec buildChain m acc =
                if m < 1 || m > n then acc
                else
                    let a, l = animals.[m-1]
                    let chainLine = if m = 2 then "She swallowed the spider to catch the fly." else $"She swallowed the {a} to catch the {animals.[m-2].fst}."
                    buildChain (m-1) (chainLine :: acc)
            let verse = buildChain n [line]
            buildVerse (n-1) (verse @ [""] @ acc)
    buildVerse stop []