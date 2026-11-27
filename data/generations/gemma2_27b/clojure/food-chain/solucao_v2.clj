(ns food-chain)

(defn recite
  "Returns the lyrics of the song: 'I Know an Old Lady Who Swallowed a Fly.'"
  [start-verse end-verse]
  (let [animals ["fly" "spider" "bird" "cat" "dog" "goat" "cow" "horse"]
        verse-lines (fn [verse-num]
                      (let [animal (nth animals (dec verse-num))]
                        (cond
                          (= verse-num 1) ["I know an old lady who swallowed a " animal "."
                                           "I don't know why she swallowed the " animal ". Perhaps she'll die."]
                          :else (concat ["I know an old lady who swallowed a " animal "."
                                         (if (= verse-num 8) "She's dead, of course!"
                                           "I don't know why she swallowed the " animal ". Perhaps she'll die.")]
                                        (map #(str "She swallowed the " % " to catch the " animal ".")
                                             (reverse (take (dec verse-num) animals)))))))
    (apply str (interleave (flatten (map verse-lines (range start-verse (inc end-verse))))
                          (repeat "\n")))))