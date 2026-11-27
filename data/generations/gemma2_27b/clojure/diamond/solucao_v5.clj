(defn diamond
  "Returns a diamond shape pattern for the given letter."
  [letter]
  (let [letters (map char (range (int \A) (inc (int letter))))
        max-width (count letters)
        midpoint (/ max-width 2)]
    (doseq [i (range max-width)]
      (let [letter (nth letters i)
            spaces (Math/abs (- i midpoint))
            padding (apply str (repeat spaces "·"))]
        (println (str padding letter (if (= i midpoint) "" (str letter padding)))))))