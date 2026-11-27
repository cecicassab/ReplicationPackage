(defn diamond
  "Returns a diamond shape pattern for the given letter."
  [letter]
  (let [letters (map char (range (int \A) (inc (int letter))))
        max-width (count letters)
        half-diamond (for [i (range max-width)]
                       (let [spaces (apply str (repeat (- max-width (inc i)) "·"))
                             letter (nth letters i)]
                         (str spaces letter "·" letter spaces "\n")))]
    (str (apply str half-diamond) (apply str (reverse (rest half-diamond))))))