(ns food-chain)

(defn recite
  "Returns the lyrics of the song: 'I Know an Old Lady Who Swallowed a Fly.'"
  [start-verse end-verse]
  (let [animals ["fly" "spider" "bird" "cat" "dog" "goat" "cow" "horse"]
        verse-lines (fn [animal-idx]
                      (cond
                        (= animal-idx 0) ["I know an old lady who swallowed a fly."
                                          "I don't know why she swallowed the fly. Perhaps she'll die."]
                        :else (concat ["I know an old lady who swallowed a " (get animals animal-idx) "."]
                                      (if (= animal-idx 7) ["She's dead, of course!"]
                                        (str "It " (case animal-idx
                                                  0 "flew"
                                                  1 "crawled"
                                                  2 "sang"
                                                  3 "meowed"
                                                  4 "barked"
                                                  5 "bleated"
                                                  6 "mooed")
                                             " and " (case animal-idx
                                                       0 "died"
                                                       1 "tickled"
                                                       2 "flew"
                                                       3 "meowed"
                                                       4 "barked"
                                                       5 "bleated"
                                                       6 "mooed") " inside her.")
                                        (apply str (interpose "\n" (map #(str "She swallowed the " % " to catch the " (get animals (dec %)) ".") (range animal-idx 1 -1))))
                                      ["I don't know why she swallowed the fly. Perhaps she'll die."]))))
    (apply str (interleave (map verse-lines (range (dec start-verse) end-verse))
                          (repeat "\n")))))