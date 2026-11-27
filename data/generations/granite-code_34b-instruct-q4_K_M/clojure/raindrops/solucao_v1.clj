(ns raindrops)

(defn convert
  "Converts a number to its corresponding string of raindrop sounds."
  [num]
  (let [raindrops (str (if (zero? (mod num 3)) "Pling" "")
                       (if (zero? (mod num 5)) "Plang" "")
                       (if (zero? (mod num 7)) "Plong" ""))]
    (if (empty? raindrops)
      (str num)
      raindrops)))