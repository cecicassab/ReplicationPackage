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
    (map vec (sort valid-combinations))))

(defn combinations
  "Generates all combinations of a given size from a list of elements."
  [elements size]
  (if (zero? size)
    [[]]
    (for [i (range (count elements))
          c (combinations (drop (inc i) elements) (dec size))]
      (cons (nth elements i) c))))