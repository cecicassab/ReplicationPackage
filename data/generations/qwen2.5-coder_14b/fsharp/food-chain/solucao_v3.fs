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
                if m = n then accChain
                else
                    let _, chainLine = animals.[m-1]
                    buildChain (m+1) (chainLine :: accChain)
            let chain = buildChain 1 []
            let verse = line :: chain @ [""] @ acc
            buildVerse (n-1) verse

    buildVerse stop []