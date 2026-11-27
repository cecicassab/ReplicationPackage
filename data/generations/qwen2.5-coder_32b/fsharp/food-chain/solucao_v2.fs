module FoodChain

let animals = 
    [ ("fly", "")
      ("spider", "It wriggled and jiggled and tickled inside her.")
      ("bird", "How absurd to swallow a bird!")
      ("cat", "Imagine that, to swallow a cat!")
      ("dog", "What a hog, to swallow a dog!")
      ("goat", "Just opened her throat and swallowed a goat!")
      ("cow", "I don't know how she swallowed a cow!")
      ("horse", "She's dead, of course!") ]

let recite start stop =
    let rec buildLyrics index acc =
        if index < start then acc
        else
            let (animal, action) = animals.[index - 1]
            let rec buildChain i chain =
                if i < 1 then chain
                else
                    let (prevAnimal, prevAction) = animals.[i - 1]
                    let line = 
                        if i = 2 && animal = "spider" then
                            sprintf "She swallowed the %s to catch the %s that %s." animal prevAnimal prevAction
                        else
                            sprintf "She swallowed the %s to catch the %s." animal prevAnimal
                    buildChain (i - 1) (line :: chain)
            let lines = 
                if animal = "horse" then
                    [sprintf "I know an old lady who swallowed a %s." animal; action]
                else
                    [sprintf "I know an old lady who swallowed a %s." animal]
                    @ (if action <> "" then [action] else [])
                    @ (buildChain index [])
                    @ ["I don't know why she swallowed the fly. Perhaps she'll die."]
            buildLyrics (index - 1) (lines @ (if index = stop then [] else [""]) @ acc)
    buildLyrics stop [] |> List.rev