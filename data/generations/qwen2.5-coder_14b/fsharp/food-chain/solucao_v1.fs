module FoodChain

let recite start stop: string list =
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

    let rec buildVerse n acc =
        if n < start then List.rev acc
        else
            let animal, line = animals.[n-1]
            let rec buildChain m accChain =
                if m < n then accChain
                else
                    let a, l = animals.[m-1]
                    let chainLine = if a = "spider" then "She swallowed the " + a + " to catch the fly." else "She swallowed the " + a + " to catch the " + animals.[m-2] |> fst + "."
                    buildChain (m-1) (chainLine :: accChain)
            let chain = buildChain (n-1) []
            buildVerse (n-1) ((line :: chain) @ ["I know an old lady who swallowed a " + animal + "."] @ acc)

    buildVerse stop []