(ns killer-sudoku-helper)

(defn combinations
  "Returns the valid combinations for a given cage."
  [cage]
  (let [sum (first cage)
        digits (rest cage)
        valid-combinations (filter #(= (reduce + %) sum) (combinations-without-repeats digits))]
    (sort valid-combinations)))

(defn combinations-without-repeats
  [digits]
  (cond
    (empty? digits) [[]]
    (empty? (rest digits)) (map list digits)
    :else (concat (mapcat #(map (fn [x] (cons % x)) (combinations-without-repeats (rest digits))) digits)
                  (combinations-without-repeats (rest digits)))))