(ns raindrops)

(defn convert
  "Converts a number to its corresponding string of raindrop sounds."
  [num]
  (let [divisors [[3 "Pling"] [5 "Plang"] [7 "Plong"]]
        sounds (reduce (fn [acc [d s]]
                         (if (zero? (mod num d))
                           (conj acc s)
                           acc))
                       []
                       divisors)]
    (if (empty? sounds)
      (str num)
      (apply str sounds))))