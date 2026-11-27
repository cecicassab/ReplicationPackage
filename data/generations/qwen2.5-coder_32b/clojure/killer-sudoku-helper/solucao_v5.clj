(ns killer-sudoku-helper)

(defn combinations
  "Returns the valid combinations for a given cage."
  [cage]
  (let [{:keys [sum size excluded]} cage
        digits (remove #(contains? excluded %) (range 1 10))]
    (->> (combinations-of digits size)
         (filter #(= sum (apply + %)))
         sort)))

(defn combinations-of
  [coll n]
  (if (zero? n)
    [[]]
    (for [x coll
          xs (combinations-of (remove #(= % x) coll) (dec n))]
      (cons x xs))))