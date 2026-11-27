(ns food-chain)

(defn recite
  "Returns the lyrics of the song: 'I Know an Old Lady Who Swallowed a Fly.'"
  [start-verse end-verse]
  (let [animals ["fly" "spider" "bird" "cat" "dog" "goat" "cow" "horse"]
        animal-actions ["I don't know why she swallowed the fly. Perhaps she'll die."
                        "It wriggled and jiggled and tickled inside her."
                        "How absurd to swallow a bird!"
                        "Imagine that, to swallow a cat!"
                        "What a hog, to swallow a dog!"
                        "Just opened her throat and swallowed a goat!"
                        "I don't know how she swallowed a cow!"
                        "She's dead, of course!"]
        swallow-line (fn [animal]
                       (str "I know an old lady who swallowed a " animal "."))
        catch-line (fn [animal action]
                     (str "She swallowed the " animal " to catch the " action "."))
        build-verse (fn [n]
                      (let [animal (nth animals n)
                            action (nth animal-actions n)]
                        (concat [(swallow-line animal)]
                                (if (= animal "horse")
                                  [action]
                                  (concat (if (> n 0) [(nth animal-actions n)])
                                          (map #(catch-line (nth animals %) (nth animals (dec %)))
                                               (range n 0 -1))
                                          [(nth animal-actions 0)])))))
        verses (map build-verse (range (dec start-verse) end-verse))]
    (clojure.string/join "\n\n" (map clojure.string/join verses))))