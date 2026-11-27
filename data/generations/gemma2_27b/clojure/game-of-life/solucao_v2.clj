(defn tick
  "Returns the next generation of the cells."
  [cells]
  (let [rows (count cells)
        cols (count (first cells))
        neighbors (fn [row col]
                    (for [r (range (max 0 (dec row))) (min (inc row) rows))
                          c (range (max 0 (dec col))) (min (inc col) cols))
                      (when (not= [r c] [row col])
                        (get-in cells [r c]))))]
    (for [row (range rows)]
      (for [col (range cols)]
        (let [live-neighbors (count (filter #(= % 1) (neighbors row col)))]
          (cond
            (= (get-in cells [row col]) 1)
            (if (or (= live-neighbors 2) (= live-neighbors 3)) 1 0)
            :else
            (if (= live-neighbors 3) 1 0)))))))