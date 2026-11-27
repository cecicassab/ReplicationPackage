(ns raindrops)

(defn convert
  "Converts a number to its corresponding string of raindrop sounds."
  [num]
  (let [sounds (cond
                 (zero? (mod num 3)) "Pling"
                 (zero? (mod num 5)) "Plang"
                 (zero? (mod num 7)) "Plong"
                 :else "")
        combined-sounds (clojure.string/join (filter identity [sounds]))]
    (if (empty? combined-sounds)
      (str num)
      combined-sounds)))