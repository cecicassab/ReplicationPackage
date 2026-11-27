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
        build-verse (fn [i]
                      (let [animal (nth animals (dec i))
                            reason (nth reasons (dec i))]
                        (condp = i
                          1 (str "I know an old lady who swallowed a " animal ".\n" reason "\n")
                          (str "I know an old lady who swallowed a " animal ".\n"
                               (clojure.string/join "\n" (map #(str "She swallowed the " (nth animals %) " to catch the " (nth animals (dec %)) ".\n") (range (dec i) 0 -1)))
                               reason "\n"))))
        verses (map build-verse (range start-verse (inc end-verse))))]
    (clojure.string/join "\n\n" verses)))