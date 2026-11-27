(ns killer-sudoku-helper)

(defn combinations
  "Returns the valid combinations for a given cage."
  [cage]
  (let [{:keys [sum digits]} cage]
    (->> (range 1 10)
         (filter #(and (<= sum %) (>= sum (* 9 (- (count digits) 1)))))
         (filter #(every? #(<= % 9) (map #(- % (first digits)) (rest digits))))
         (map #(vector (first digits) %))
         (filter #(apply distinct? %))
         (sort))))