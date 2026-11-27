(ns raindrops)

(defn convert
  "Converts a number to its corresponding string of raindrop sounds."
  [num]
  (let [sounds (cond
                 (zero? (rem num 3)) "Pling"
                 (zero? (rem num 5)) "Plang"
                 (zero? (rem num 7)) "Plong"
                 :else "")]
    (if (empty? sounds)
      (str num)
      (str sounds))))