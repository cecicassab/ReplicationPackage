(ns food-chain)

(defn recite
  "Returns the lyrics of the song: 'I Know an Old Lady Who Swallowed a Fly.'"
  [start-verse end-verse]
  (let [animals ["fly" "spider" "bird" "cat" "dog" "goat" "cow" "horse"]
        reasons ["I don't know why she swallowed the fly. Perhaps she'll die."
                 "It wriggled and jiggled and tickled inside her."
                 "How absurd to swallow a bird!"
                 "Imagine that, to swallow a cat!"
                 "What a hog, to swallow a dog!"
                 "Just opened her throat and swallowed a goat!"
                 "I don't know how she swallowed a cow!"
                 "She's dead, of course!"]
        verses (map-indexed (fn [i animal]
                              (let [prev-animals (take i animals)
                                    prev-reasons (take i reasons)]
                                (str "I know an old lady who swallowed a " animal ".\n"
                                     (if (seq prev-animals)
                                       (str (clojure.string/join " that " prev-animals) ".\n")
                                       "")
                                     (clojure.string/join "\n" (reverse prev-reasons))
                                     "\nI don't know why she swallowed the fly. Perhaps she'll die.\n")))
                            animals)]
    (map verses (range (dec start-verse) end-verse))))