(ns killer-sudoku-helper)

(defn combinations
  "Returns the valid combinations for a given cage."
  [cage]
  (let [sum (:sum cage)
        size (:size cage)
        digits (range 1 10)
        valid-combos (filter #(= sum (apply + %))
                           (filter #(= size (count %))
                                   (map set (combinations digits size))))]
    (map vec (sort valid-combos))))

(defn combinations
  [coll n]
  (if (zero? n)
    [[]]
    (mapcat (fn [x] (map (fn [xs] (cons x xs))
                         (combinations (remove #{x} coll) (dec n))))
            coll)))