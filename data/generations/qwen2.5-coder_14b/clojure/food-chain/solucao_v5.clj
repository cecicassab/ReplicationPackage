(ns food-chain)

(defn recite
  "Returns the lyrics of the song: 'I Know an Old Lady Who Swallowed a Fly.'"
  [start-verse end-verse]
  (let [animals ["fly" "spider" "bird" "cat" "dog" "goat" "cow" "horse"]
        lines ["" "I don't know why she swallowed the fly. Perhaps she'll die."
               "It wriggled and jiggled and tickled inside her."
               "How absurd to swallow a bird!"
               "Imagine that, to swallow a cat!"
               "What a hog, to swallow a dog!"
               "Just opened her throat and swallowed a goat!"
               "I don't know how she swallowed a cow!"
               "She's dead, of course!"]
        verse (fn [n]
                (let [animal (nth animals (dec n))]
                  (concat [(str "I know an old lady who swallowed a " animal ".")]
                          (if (= animal "horse")
                            [lines 8]
                            (mapcat (fn [i]
                                      (if (= i (dec n))
                                        [(str "She swallowed the " animal " to catch the " (nth animals i) ".")]
                                        [(str "She swallowed the " (nth animals i) " to catch the " (nth animals (inc i)) ".")]))
                                    (range (dec n) -1 -1))
                          [(lines (if (= animal "spider") 1 0))])))]
    (clojure.string/join "\n\n" (map (fn [n] (clojure.string/join "\n" (verse n))) (range start-verse (inc end-verse))))))