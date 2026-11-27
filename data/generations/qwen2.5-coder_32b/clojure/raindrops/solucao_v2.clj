(ns raindrops)

(defn convert
  "Converts a number to its corresponding string of raindrop sounds."
  [num]
  (let [sounds (cond-> []
                 (zero? (mod num 3)) (conj "Pling")
                 (zero? (mod num 5)) (conj "Plang")
                 (zero? (mod num 7)) (conj "Plong"))]
    (if (seq sounds)
      (clojure.string/join sounds)
      (str num))))