(ns raindrops)

(defn convert
  "Converts a number to its corresponding string of raindrop sounds."
  [num]
  (let [sounds [[3 "Pling"] [5 "Plang"] [7 "Plong"]]
        result (reduce (fn [acc [d s]]
                         (if (zero? (mod num d))
                           (str acc s)
                           acc))
                       ""
                       sounds)]
    (if (empty? result)
      (str num)
      result)))