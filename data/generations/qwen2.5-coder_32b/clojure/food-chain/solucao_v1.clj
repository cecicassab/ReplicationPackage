(ns food-chain)

(defn recite
  "Returns the lyrics of the song: 'I Know an Old Lady Who Swallowed a Fly.'"
  [start-verse end-verse]
  (let [animals ["fly" "spider" "bird" "cat" "dog" "goat" "cow" "horse"]
        actions ["" "It wriggled and jiggled and tickled inside her." "How absurd to swallow a bird!" "Imagine that, to swallow a cat!" "What a hog, to swallow a dog!" "Just opened her throat and swallowed a goat!" "I don't know how she swallowed a cow!" "She's dead, of course!"]
        reasons ["Perhaps she'll die." (str "She swallowed the spider to catch the fly. Perhaps she'll die.")]
        build-verse (fn [n]
                      (concat [(str "I know an old lady who swallowed a " (nth animals n) ".")
                               (nth actions n)]
                              (if (= n 7)
                                []
                                (map #(str "She swallowed the " (nth animals %) (if (= % 1) " that wriggled and jiggled and tickled inside her" "") " to catch the " (nth animals (dec %)) ".") (range n 0 -1)))
                              reasons))]
    (clojure.string/join "\n" (interpose "" (mapcat build-verse (range (dec start-verse) end-verse))))))