(ns game-of-life)

(defn tick
  "Returns the next generation of the cells."
  [cells]
  (let [height (count cells)
        width (count (first cells))
        neighbors [[-1 -1] [-1 0] [-1 1] [0 -1] [0 1] [1 -1] [1 0] [1 1]]
        live-neighbors-count (fn [x y]
                               (count (filter #(= 1 %)
                                              (for [[dx dy] neighbors
                                                    :let [nx (+ x dx)
                                                          ny (+ y dy)]
                                                    (when (and (>= nx 0) (< nx height)
                                                              (>= ny 0) (< ny width))
                                                      (get-in cells [nx ny]))))))
        next-cell (fn [x y]
                   (let [live-count (live-neighbors-count x y)
                         current-cell (get-in cells [x y])]
                     (cond
                       (and (= current-cell 1) (or (= live-count 2) (= live-count 3))) 1
                       (and (= current-cell 0) (= live-count 3)) 1
                       :else 0)))]
    (vec (for [x (range height)]
           (vec (for [y (range width)]
                  (next-cell x y)))))))