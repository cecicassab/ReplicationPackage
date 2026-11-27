(ns go-counting)

(defn territory [grid [x y]]
  (let [width (count (first grid))
        height (count grid)
        in-bounds? (fn [x y] (and (>= x 0) (< x width) (>= y 0) (< y height)))
        neighbors [[0 1] [1 0] [0 -1] [-1 0]]
        visited (atom #{})
        explore (fn [x y color]
                  (when (and (in-bounds? x y) (not (contains? @visited [x y])))
                    (swap! visited conj [x y])
                    (let [cell (get-in grid [y x])]
                      (cond
                        (= cell :black) (reduce explore neighbors (repeat color))
                        (= cell :white) (reduce explore neighbors (repeat color))
                        (= cell :empty) color
                        :else nil))))
    (explore x y (get-in grid [y x]))))

(defn territories [grid]
  (loop [x 0
         y 0
         result {}
         while (<= y (dec (count grid)))]
    (if (>= x (count (first grid)))
      (recur 0 (inc y) result)
      (let [cell (get-in grid [y x])]
        (if (= cell :empty)
          (let [color (territory grid [x y])]
            (if color
              (update result color conj [x y])
              result))
          result))))))