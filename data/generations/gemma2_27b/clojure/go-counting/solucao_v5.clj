(ns go-counting)

(defn territory [grid [x y]]
  (let [n (count grid)
        in-bounds? (fn [x y] (and (>= x 0) (< x n) (>= y 0) (< y n)))
        neighbors [[0 1] [1 0] [0 -1] [-1 0]]
        visited (atom #{})
        explore (fn [x y player]
                  (when (and (in-bounds? x y) (not (contains? @visited [x y])))
                    (swap! visited conj [x y])
                    (let [cell (get-in grid [x y])]
                      (cond
                        (= cell player) (doall (map explore neighbors (repeat player)))
                        (= cell :empty) (doall (map explore neighbors player))
                        :else nil))))
    (explore x y (get-in grid [x y]))
    (set (keys @visited))))

(defn territories [grid]
  (reduce (fn [acc [x y]]
            (let [player (get-in grid [x y])]
              (if (not= player :empty)
                (update acc player conj (territory grid [x y]))
                acc)))
          {}
          (for [x (range (count grid)) y (range (count (first grid)))] [x y])))