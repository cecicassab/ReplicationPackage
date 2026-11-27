(ns food-chain)

(defn recite
  "Returns the lyrics of the song: 'I Know an Old Lady Who Swallowed a Fly.'"
  [start-verse end-verse]
  (let [animals ["fly" "spider" "bird" "cat" "dog" "goat" "cow" "horse"]
        actions ["swallowed" "caught"]
        descriptions ["It wriggled and jiggled and tickled inside her."]]
    (for [verse (range start-verse (inc end-verse))]
      (let [animal (nth animals (dec verse))
            previous-animal (if (> verse 1) (nth animals (dec verse) -1) nil)]
        (str
         (if (= verse 1)
           "I know an old lady who swallowed a fly.\n"
           (str "I know an old lady who swallowed a " animal ".\n"))
         (if previous-animal
           (str "She swallowed the " animal " to catch the " previous-animal ".\n")
           "")
         (if (= verse 1)
           "I don't know why she swallowed the fly. Perhaps she'll die.\n"
           "")
         (if (= verse end-verse)
           "She's dead, of course!\n"
           ""))))))