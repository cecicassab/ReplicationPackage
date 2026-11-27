(ns killer-sudoku-helper)

(defn combinations
  "Returns the valid combinations for a given cage."
  [cage]
  (let [{:keys [sum digits]} cage]
    (->> (range 1 10)
         (filter #(and (<= % sum) (not (contains? digits %))))
         (combinations-helper sum digits)
         (sort))))
  
  (defn combinations-helper
    [remaining-sum remaining-digits numbers]
    (cond
      (zero? remaining-sum) (if (empty? remaining-digits) [[]] [])
      (empty? numbers) []
      :else
      (let [first-digit (first numbers)]
        (concat (map (fn [combination] (cons first-digit combination))
                     (combinations-helper (- remaining-sum first-digit) (disj remaining-digits first-digit) (rest numbers)))
                (combinations-helper remaining-sum remaining-digits (rest numbers)))))))