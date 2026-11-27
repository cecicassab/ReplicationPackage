(ns food-chain)

(defn recite
  "Returns the lyrics of the song: 'I Know an Old Lady Who Swallowed a Fly.'"
  [start-verse end-verse]
  (let [animals ["fly" "spider" "bird" "cat" "dog" "goat" "cow" "horse"]
        actions ["swallowed" "caught"]
        descriptions ["It wriggled and jiggled and tickled inside her."]]
    (loop [verse start-verse]
      (if (> verse end-verse)
        ""
        (str (format "I know an old lady who swallowed a %s.\n" (animals (dec verse)))
             (if (= verse 1)
               ""
               (str (format "She swallowed the %s to catch the %s.\n" (animals (dec verse)) (animals (dec (dec verse))))
                    (apply str (repeat (dec verse) (str (format "She swallowed the %s to catch the %s.\n" (animals (dec (dec verse))) (animals (dec (dec (dec verse)))))))))))
             (if (= verse 1)
               "I don't know why she swallowed the fly. Perhaps she'll die.\n"
               (str "I don't know why she swallowed the fly. Perhaps she'll die.\n"))
             (recur (inc verse)))))))