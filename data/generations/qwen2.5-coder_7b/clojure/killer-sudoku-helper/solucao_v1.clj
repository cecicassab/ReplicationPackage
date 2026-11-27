(ns killer-sudoku-helper)

(defn combinations
  "Returns the valid combinations for a given cage."
  [cage]
  (let [{:keys [sum digits]} cage]
    (letfn [(valid-combo? [combo]
              (and (= (reduce + combo) sum)
                   (every? #(<= 1 % 9) combo)
                   (distinct? combo)))]
      (sort (filter valid-combo? (combinations-with-digits digits sum)))))
  (fn combinations-with-digits [digits sum]
    (cond
      (zero? sum) [[]]
      (empty? digits) []
      :else
      (let [d (first digits)]
        (concat (map #(cons d %) (combinations-with-digits (rest digits) (- sum d)))
                (combinations-with-digits (rest digits) sum)))))))