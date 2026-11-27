(ns food-chain)

(defn recite
  "Returns the lyrics of the song: 'I Know an Old Lady Who Swallowed a Fly.'"
  [start-verse end-verse]
  (let [animals ["fly" "spider" "bird" "cat" "dog" "goat" "cow" "horse"]
        verse-lines (fn [animal-idx]
                      (if (= animal-idx 0)
                        ["I know an old lady who swallowed a fly."
                         "I don't know why she swallowed the fly. Perhaps she'll die."]
                        (let [prev-animal (animals (dec animal-idx))]
                          (concat ["I know an old lady who swallowed a " animal "."]
                                  (if (= animal-idx 7) ["She's dead, of course!"]
                                    ["I don't know why she swallowed the " animal "." "Perhaps she'll die."])
                                  (map #(str "She swallowed the " % " to catch the " animal ".")
                                       (reverse (take animal-idx animals))))))))]
    (apply str (flatten (map verse-lines (range (dec start-verse) end-verse))))))