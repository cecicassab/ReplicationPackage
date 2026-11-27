(ns killer-sudoku-helper)

(defn combinations
  "Returns the valid combinations for a given cage."
  [cage]
  (let [digits (vec (range 1 10))
        sum (last cage)
        possible-digits (remove (set cage) digits)]
    (for [d1 possible-digits
          d2 (remove #{d1} possible-digits)
          :when (= (+ d1 d2) sum)]
      [d1 d2])))