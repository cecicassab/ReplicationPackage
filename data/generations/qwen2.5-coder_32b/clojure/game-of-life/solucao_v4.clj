(ns game-of-life)

(defn tick
  "Returns the next generation of the cells."
  [cells]
  (let [rows (count cells)
        cols (count (first cells))
        neighbors [[-1 -1] [-1 0] [-1 1] [0 -1] [0 1] [1 -1] [1 0] [1 1]]
        live-neighbors-count (fn [r c]
                               (reduce (fn [acc [dr dc]]
                                         (let [nr (+ r dr)
                                               nc (+ c dc)]
                                           (if (and (>= nr 0) (< nr rows) (>= nc 0) (< nc cols))
                                             (+ acc (get-in cells [nr nc]))
                                             acc)))
                                         0
                                         neighbors))]
    (vec (for [r (range rows)]
           (vec (for [c (range cols)]
                  (let [live-neighbors (live-neighbors-count r c)
                        cell (get-in cells [r c])]
                    (cond
                      (and (= cell 1) (or (= live-neighbors 2) (= live-neighbors 3))) 1
                      (and (= cell 0) (= live-neighbors 3)) 1
                      :else 0)))))))