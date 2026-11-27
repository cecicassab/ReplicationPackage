(ns game-of-life)

(defn tick
  "Returns the next generation of the cells."
  [cells]
  (letfn [(count-live-neighbors [i j cells rows cols]
            (let [min-row 0
                  max-row (dec rows)
                  min-col 0
                  max-col (dec cols)]
              (->> (for [di (list (dec i) i (inc i))]
                     (for [dj (list (dec j) j (inc j))]
                       [di dj]))
                   (flatten 1)
                   (remove #(= % [i j]))
                   (filter (fn [[x y]] (and (<= min-row x max-row) (<= min-col y max-col))))
                   (map (fn [[x y]] (get-in cells [x y])))
                   (reduce + 0))))
          (apply-rules [current count]
            (if (= current 1)
              (if (or (= count 2) (= count 3)) 1 0)
              (if (= count 3) 1 0)))]
    (let [rows (count cells)
          cols (count (first cells))]
      (vec (for [i (range rows)]
             (vec (for [j (range cols)]
                    (let [current (get-in cells [i j])
                          count (count-live-neighbors i j cells rows cols)]
                      (apply-rules current count)))))))))