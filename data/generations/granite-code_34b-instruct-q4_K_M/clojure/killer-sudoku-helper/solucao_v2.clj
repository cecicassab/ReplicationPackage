(ns killer-sudoku-helper)

(defn combinations
  "Returns the valid combinations for a given cage."
  [cage]
  (let [digits (vec (range 1 10))
        sum (last cage)]
    (filter #(= sum (reduce + %))
            (for [d1 digits
                  d2 digits
                  :when (not= d1 d2)
                  d3 digits
                  :when (not= d1 d3)
                  :when (not= d2 d3)]
              [d1 d2 d3]))))