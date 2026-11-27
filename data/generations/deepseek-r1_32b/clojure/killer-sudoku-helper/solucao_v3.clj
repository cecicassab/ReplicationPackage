(ns killer-sudoku-helper)

(defn combinations
  "Returns the valid combinations for a given cage."
  [cage]
  (let [sum (:sum cage)
        size (:size cage)
        excluded (or (:excluded cage) #{} )]
    (letfn [(generate-combinations [size]
              (if (zero? size)
                [ [] ]
                (for [comb (generate-combinations (dec size))
                      n (range (if (empty? comb) 1 (inc (last comb))) 10)]
                  (conj comb n))))]
      (let [all-combs (generate-combinations size)]
        (filter (fn [comb]
                  (and (= (apply + comb) sum)
                       (every? (fn [d] (not (contains? excluded d))) comb)))
                all-combs)))))