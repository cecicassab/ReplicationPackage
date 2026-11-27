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
                (let [animal (nth animals (dec n))
                      line (nth lines (dec n))]
                  (concat [(str "I know an old lady who swallowed a " animal ".")
                          line]
                          (when (not= animal "horse")
                            (map (fn [i]
                                   (let [a (nth animals (- n i 1))]
                                     (str "She swallowed the " a " to catch the "
                                          (if (= a "spider")
                                            (str a " that " (nth lines (dec i)))
                                            a) ".")
                                     ))
                                 (range 1 n))))))]
    (clojure.string/join "\n\n"
                         (map (fn [i] (clojure.string/join "\n" (verse i)))
                              (range start-verse (inc end-verse))))))