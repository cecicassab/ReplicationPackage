(defn diamond
  "Returns a diamond shape pattern for the given letter."
  [letter]
  (let [alphabet (map char (range (int \A) (inc (int letter))))
        midpoint (dec (count alphabet))
        build-row (fn [row-letter row-index]
                    (let [spaces (Math/abs (- midpoint row-index))]
                      (str (repeat spaces \·)
                           (if (= row-index midpoint)
                             row-letter
                             (str row-letter \· row-letter))
                           (repeat spaces \·))))
        ]
    (doseq [row-index (range (count alphabet))]
      (println (build-row (nth alphabet row-index) row-index)))))