(defn diamond
  "Returns a diamond shape pattern for the given letter."
  [letter]
  (let [alphabet (map char (range (int \A) (inc (int letter))))
        midpoint (dec (count alphabet))]
    (doseq [i (range (count alphabet))]
      (let [spaces (Math/abs (- i midpoint))
            letter (nth alphabet i)
            row (str (repeat spaces \space) letter (if (= i midpoint) "" (str letter (repeat (- (* 2 (- midpoint i)) 1) \space))) ))]
        (println row)))))