(defn tick
  "Returns the next generation of the cells."
  [cells]
  (letfn [(count-live-neighbors [row col]
            (reduce + (for [r (range (max 0 (- row 1))) (range (+ row 2))
                            c (range (max 0 (- col 1))) (range (+ col 2))]
                       (if (and (not= r row) (not= c col) (get cells [r c])) 1 0))))
          (apply-rules [cell row col]
            (cond
              (and (= cell 1) (<= 2 (count-live-neighbors row col)) (<= (count-live-neighbors row col) 3)) 1
              (= cell 0) (if (= 3 (count-live-neighbors row col)) 1 0)
              :else 0))]
    (vec (for [row (range (count cells))]
           (vec (for [col (range (count (first cells)))]
                  (apply-rules (get cells [row col]) row col)))))))