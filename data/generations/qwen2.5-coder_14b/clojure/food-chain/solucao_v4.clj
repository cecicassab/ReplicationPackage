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
        verse-lines (fn [n]
                      (let [animal (nth animals (dec n))]
                        (concat [(str "I know an old lady who swallowed a " animal ".")]
                                (if (= animal "horse")
                                  [(last lines)]
                                  (concat (if (= animal "spider")
                                           [(nth lines 2)]
                                           [])
                                          (map (fn [i]
                                                 (let [a (nth animals i)]
                                                   (str "She swallowed the " a " to catch the " (if (= a "spider") "fly" (str (nth animals (dec i)) " that " (nth lines (if (= a "spider") 1 3)))) "."))
                                               (range (dec n) -1 -1))
                                          [(nth lines 1)])))))]
    (clojure.string/join "\n" (mapcat verse-lines (range start-verse (inc end-verse))))))