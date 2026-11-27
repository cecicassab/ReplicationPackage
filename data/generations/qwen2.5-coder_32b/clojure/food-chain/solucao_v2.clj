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
        swallow-line (fn [animal] (str "I know an old lady who swallowed a " animal "."))
        catch-line (fn [animal action]
                     (if (= animal "spider")
                       (str "She swallowed the " animal " to catch the fly.")
                       (str "She swallowed the " animal " to catch the " (nth animals (- (inc (.indexOf animals animal)) 2)) " that " action ".")))]
    (clojure.string/join "\n"
                         (for [i (range (dec start-verse) end-verse)]
                           (concat [(swallow-line (nth animals i))]
                                   (if (< i 7) [(nth animal-actions i)])
                                   (for [j (range (dec i) -1 -1)]
                                     (catch-line (nth animals (inc j)) (nth animal-actions j))))))))