(ns killer-sudoku-helper)

(defn combinations
  "Returns the valid combinations for a given cage."
  [cage]
  (let [sum (:sum cage)
        size (:size cage)
        digits (range 1 10)
        valid-combinations (filter #(= sum (apply + %))
                                 (filter #(= size (count %))
                                         (map set (combinations digits size))))]
    (sort valid-combinations)))

(defn combinations
  [coll n]
  (if (zero? n)
    [[]]
    (mapcat (fn [x]
              (map (fn [xs] (cons x xs))
                   (combinations (remove #{x} coll) (dec n))))
            coll)))