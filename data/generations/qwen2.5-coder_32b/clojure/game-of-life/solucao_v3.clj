(ns game-of-life)

(defn tick
  "Returns the next generation of the cells."
  [cells]
  (let [rows (count cells)
        cols (count (first cells))
        neighbors (fn [r c]
                    (for [dr [-1 0 1]
                          dc [-1 0 1]
                          :when (not= dr dc 0)]
                      [(+ r dr) (+ c dc)]))
        live-neighbors (fn [r c]
                         (->> (neighbors r c)
                              (filter (fn [[nr nc]]
                                        (and (>= nr 0) (< nr rows)
                                             (>= nc 0) (< nc cols)
                                             (= (get-in cells [nr nc]) 1))))
                              count))
        next-cell (fn [r c]
                    (let [live-count (live-neighbors r c)
                          current (get-in cells [r c])]
                      (cond
                        (and (= current 1) (or (= live-count 2) (= live-count 3))) 1
                        (and (= current 0) (= live-count 3)) 1
                        :else 0)))]
    (vec (for [r (range rows)]
           (vec (for [c (range cols)]
                  (next-cell r c))))))