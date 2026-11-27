(ns game-of-life)

(defn tick
  "Returns the next generation of the cells."
  [cells]
  (let [height (count cells)
        width (count (first cells))
        get-cell #(get-in cells %)
        get-alive-neighbors (fn [x y]
                              (let [neighbors [[-1 -1] [-1 0] [-1 1] [0 -1] [0 1] [1 -1] [1 0] [1 1]]]
                                (count (filter #(= 1 (get-cell (+ x (first %)) (+ y (second %)))) neighbors))))]
    (vec (for [x (range 0 height)]
           (vec (for [y (range 0 width)]
                  (let [alive (get-cell x y)
                        neighbors (get-alive-neighbors x y)]
                    (if (and (= 1 alive) (or (= 2 neighbors) (= 3 neighbors))) 1
                        (if (= 3 neighbors) 1 0)))))))))