module FoodChain

let recite start stop: string list =
    let animals = 
        ["fly"; "spider"; "bird"; "cat"; "dog"; "goat"; "cow"; "horse"]
        |> List.skip (start - 1)
        |> List.take (stop - start + 1)

    let rec buildLyrics animals acc =
        match animals with
        | [] -> acc
        | head::tail ->
            let lyrics =
                match head with
                | "fly" -> 
                    "I know an old lady who swallowed a fly.\nI don't know why she swallowed the fly. Perhaps she'll die."
                | "spider" -> 
                    "I know an old lady who swallowed a spider.\nIt wriggled and jiggled and tickled inside her.\nShe swallowed the spider to catch the fly.\nI don't know why she swallowed the fly. Perhaps she'll die."
                | "bird" -> 
                    "I know an old lady who swallowed a bird.\nHow absurd to swallow a bird!\nShe swallowed the bird to catch the spider that wriggled and jiggled and tickled inside her.\nShe swallowed the spider to catch the fly.\nI don't know why she swallowed the fly. Perhaps she'll die."
                | "cat" -> 
                    "I know an old lady who swallowed a cat.\nImagine that, to swallow a cat!\nShe swallowed the cat to catch the bird.\nShe swallowed the bird to catch the spider that wriggled and jiggled and tickled inside her.\nShe swallowed the spider to catch the fly.\nI don't know why she swallowed the fly. Perhaps she'll die."
                | "dog" -> 
                    "I know an old lady who swallowed a dog.\nWhat a hog, to swallow a dog!\nShe swallowed the dog to catch the cat.\nShe swallowed the cat to catch the bird.\nShe swallowed the bird to catch the spider that wriggled and jiggled and tickled inside her.\nShe swallowed the spider to catch the fly.\nI don't know why she swallowed the fly. Perhaps she'll die."
                | "goat" -> 
                    "I know an old lady who swallowed a goat.\nJust opened her throat and swallowed a goat!\nShe swallowed the goat to catch the dog.\nShe swallowed the dog to catch the cat.\nShe swallowed the cat to catch the bird.\nShe swallowed the bird to catch the spider that wriggled and jiggled and tickled inside her.\nShe swallowed the spider to catch the fly.\nI don't know why she swallowed the fly. Perhaps she'll die."
                | "cow" -> 
                    "I know an old lady who swallowed a cow.\nI don't know how she swallowed a cow!\nShe swallowed the cow to catch the goat.\nShe swallowed the goat to catch the dog.\nShe swallowed the dog to catch the cat.\nShe swallowed the cat to catch the bird.\nShe swallowed the bird to catch the spider that wriggled and jiggled and tickled inside her.\nShe swallowed the spider to catch the fly.\nI don't know why she swallowed the fly. Perhaps she'll die."
                | "horse" -> 
                    "I know an old lady who swallowed a horse.\nShe's dead, of course!"
                | _ -> ""
            buildLyrics tail (acc @ [lyrics])

    buildLyrics animals []