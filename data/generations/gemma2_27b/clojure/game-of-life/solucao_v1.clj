(defn tick
  "Returns the next generation of the cells."
  [cells]
  (let [rows (count cells)
        cols (count (first cells))
        neighbors (fn [row col]
                    (for [r (range (max 0 (- row 1))) (min (inc row) rows)]
                      (for [c (range (max 0 (- col 1))) (min (inc col) cols)]
                        (if (= [row col] [r c])
                          0
                          (cells r c)))))]
    (mapv (fn [row]
            (mapv (fn [cell col]
                     (let [live-neighbors (count (filter #(= % 1) (neighbors row col)))]
                       (cond
                         (and (= cell 1) (or (= live-neighbors 2) (= live-neighbors 3))) 1
                         (= cell 0) (if (= live-neighbors 3) 1 0)
                         :else 0)))
                  row (range (count row)))))
         cells)))