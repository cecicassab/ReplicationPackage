(ns raindrops)

(defn convert
  "Converts a number to its corresponding string of raindrop sounds."
  [num]
  (let [sounds (cond
                (zero? (mod num 3)) "Pling"
                (zero? (mod num 5)) "Plang"
                (zero? (mod num 7)) "Plong"
                :else "")]
    (if (empty? sounds)
      (str num)
      (clojure.string/join sounds))))