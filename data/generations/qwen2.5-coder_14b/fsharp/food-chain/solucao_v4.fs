module FoodChain

let recite start stop: string list =
    let animals = [
        "fly"; "spider"; "bird"; "cat"; "dog"; "goat"; "cow"; "horse"
    ]
    let reasons = [
        "I don't know why she swallowed the fly. Perhaps she'll die.";
        "It wriggled and jiggled and tickled inside her.";
        "How absurd to swallow a bird!";
        "Imagine that, to swallow a cat!";
        "What a hog, to swallow a dog!";
        "Just opened her throat and swallowed a goat!";
        "I don't know how she swallowed a cow!";
        "She's dead, of course!"
    ]
    let rec buildVerse n acc =
        if n < start then List.rev acc
        else
            let animal = animals.[n-1]
            let reason = reasons.[n-1]
            let rec buildChain m accChain =
                if m < 1 then accChain
                else
                    let prevAnimal = animals.[m-1]
                    let line = if m = 2 then "She swallowed the spider to catch the fly." else $"She swallowed the {prevAnimal} to catch the {animals.[m-2]} that wriggled and jiggled and tickled inside her."
                    buildChain (m-1) (line :: accChain)
            let chain = buildChain n []
            let verse = [ $"I know an old lady who swallowed a {animal}."; reason ] @ chain
            buildVerse (n-1) (verse @ acc)
    buildVerse stop []