module FoodChain

let private animals = 
    [ ("fly", "")
      ("spider", "It wriggled and jiggled and tickled inside her.")
      ("bird", "How absurd to swallow a bird!")
      ("cat", "Imagine that, to swallow a cat!")
      ("dog", "What a hog, to swallow a dog!")
      ("goat", "Just opened her throat and swallowed a goat!")
      ("cow", "I don't know how she swallowed a cow!")
      ("horse", "She's dead, of course!") ]

let private swallowedPhrases = 
    [ ("fly", "I don't know why she swallowed the fly. Perhaps she'll die.")
      ("spider", "She swallowed the spider to catch the fly.")
      ("bird", "She swallowed the bird to catch the spider")
      ("cat", "She swallowed the cat to catch the bird")
      ("dog", "She swallowed the dog to catch the cat")
      ("goat", "She swallowed the goat to catch the dog")
      ("cow", "She swallowed the cow to catch the goat") ]

let private getAnimalPhrase index = 
    let (animal, phrase) = animals.[index]
    match phrase with
    | "" -> sprintf "I know an old lady who swallowed a %s." animal
    | _ -> sprintf "I know an old lady who swallowed a %s.\n%s" animal phrase

let private getSwallowedPhrases index = 
    [index .. 1 .. 0]
    |> List.map (fun i -> 
        let (animal, phrase) = animals.[i]
        match Map.tryFind animal (Map.ofList swallowedPhrases) with
        | Some p when i = 1 -> sprintf "%s that %s." p (snd animals.[1])
        | Some p -> p
        | None -> failwith "Unexpected animal")

let recite start stop = 
    [start .. stop]
    |> List.collect (fun i -> 
        let animalPhrase = getAnimalPhrase (i - 1)
        let swallowedPhrases = getSwallowedPhrases (i - 1)
        animalPhrase :: swallowedPhrases @ [""])
    |> List.filter (fun s -> s <> "")