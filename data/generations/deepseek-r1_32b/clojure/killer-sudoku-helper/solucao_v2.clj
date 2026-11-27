(ns killer-sudoku-helper)

(defn combinations
  "Returns the valid combinations for a given cage."
  [cage]
  (let [size (:size cage)
        sum (:sum cage)
        used-digits (:used-digits cage)]
    (let [helper (fn [current start current-sum]
                   (if (= (count current) size)
                     (if (= current-sum sum)
                       [current]
                       [])
                     (apply concat
                            (for [d (range start 10)
                                  :when (<= (+ current-sum d) sum)]
                              (helper (conj current d) (inc d) (+ current-sum d))))))]
      (let [all-combinations (helper [] 1 0)]
        (filter (fn [comb] (every? (fn [d] (not (contains? used-digits d))) comb)) all-combinations)))))