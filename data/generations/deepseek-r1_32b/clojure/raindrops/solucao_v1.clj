(ns raindrops)

(defn convert
  "Converts a number to its corresponding string of raindrop sounds."
  [num]
  (let [divisors [[3 "Pling"] [5 "Plang"] [7 "Plong"]]
        sounds (map (fn [[d s]] (if (zero? (mod num d)) s)) divisors)]
    (let [result (apply str (filter identity sounds))]
      (if (empty? result) (str num) result))))