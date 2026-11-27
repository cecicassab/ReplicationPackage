(ns game-of-life)

(defn tick
  "Returns the next generation of the cells."
  [cells]
  (let [rows (count cells)
        cols (if (zero? rows) 0 (count (first cells)))
        deltas [[-1 -1] [-1 0] [-1 1]
                [0 -1]          [0 1]
                [1 -1] [1 0] [1 1]]
        next-row (fn [i]
                   (map (fn [j]
                          (let [current-state (get-in cells [i j])
                                live-count (reduce + 0
                                                 (map (fn [[di dj]]
                                                       (let [ni (+ i di)
                                                             nj (+ j dj)]
                                                         (if (and (>= ni 0) (< ni rows) (>= nj 0) (< nj cols))
                                                           (get-in cells [ni nj])
                                                           0)))
                                                       deltas))]
                            (cond
                              (and (= current-state 1) (or (= live-count 2) (= live-count 3))) 1
                              (and (= current-state 0) (= live-count 3)) 1
                              :else 0)))
                        (range cols)))]
    (if (zero? rows)
      []
      (map next-row (range rows)))))