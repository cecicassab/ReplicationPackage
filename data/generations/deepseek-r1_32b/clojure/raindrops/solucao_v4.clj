(ns raindrops)

(defn convert
  "Converts a number to its corresponding string of raindrop sounds."
  [num]
  (let [parts (for [[divisor sound] [[3 "Pling"] [5 "Plang"] [7 "Plong"]]
                   :when (zero? (mod num divisor))]
                sound)]
    (if (empty? parts)
      (str num)
      (apply str parts))))