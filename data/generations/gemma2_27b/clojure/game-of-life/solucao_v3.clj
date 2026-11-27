(defn tick
  "Returns the next generation of the cells."
  [cells]
  (let [rows (count cells)
        cols (count (first cells))
        neighbors (fn [row col]
                    (for [r (range (max 0 (- row 1))) (min row (+ row 2))]
                      (for [c (range (max 0 (- col 1))) (min col (+ col 2))]
                        (when (not= [r c] [row col])
                          (get-in cells [r c]))))))]
    (mapv (fn [row-idx]
            (mapv (fn [col-idx]
                     (let [live-neighbors (count (filter #(= % 1) (neighbors row-idx col-idx)))]
                       (cond
                         (= (get-in cells [row-idx col-idx]) 1)
                         (if (or (= live-neighbors 2) (= live-neighbors 3)) 1 0)
                         :else
                         (if (= live-neighbors 3) 1 0))))
                  (range cols)))))
         (range rows))))