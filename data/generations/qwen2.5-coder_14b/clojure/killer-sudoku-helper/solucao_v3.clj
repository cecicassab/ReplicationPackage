(ns killer-sudoku-helper)

(defn combinations
  "Returns the valid combinations for a given cage."
  [cage]
  (let [sum (:sum cage)
        size (:size cage)
        digits (range 1 10)
        valid-combos (filter #(= sum (apply + %)) (combinations digits size))]
    (filter (fn [combo] (every? (fn [digit] (not (contains? (:exclusions cage) digit))) combo)) valid-combos)))

(defn combinations
  [digits size]
  (if (= size 1)
    (map list digits)
    (for [d digits
          c (combinations (remove #{d} digits) (dec size))]
      (cons d c))))