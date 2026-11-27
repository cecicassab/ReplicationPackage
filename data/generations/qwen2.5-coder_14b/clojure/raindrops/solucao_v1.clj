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
      (apply str (for [d [3 5 7]
                      :when (zero? (mod num d))]
                   (case d
                     3 "Pling"
                     5 "Plang"
                     7 "Plong"))))))