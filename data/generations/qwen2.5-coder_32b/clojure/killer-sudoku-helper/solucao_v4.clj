(ns killer-sudoku-helper)

(defn combinations
  "Returns the valid combinations for a given cage."
  [cage]
  (let [{:keys [sum size constraints]} cage
        digits (range 1 10)
        valid-combs (filter #(and (= sum (apply + %))
                                  (apply distinct? %)
                                  (every? (complement %) constraints))
                            (combinations-of digits size))]
    (sort valid-combs)))

(defn combinations-of
  "Generate all combinations of a given size from a collection."
  [coll size]
  (if (zero? size)
    [[]]
    (apply concat
           (for [x coll
                 xs (combinations-of (drop-while #(not= % x) coll) (dec size))]
             (list (cons x xs))))))