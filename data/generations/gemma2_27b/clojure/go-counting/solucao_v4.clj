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
                        (= cell :empty) (reduce explore neighbors (repeat color))
                        :else nil))))
    (explore x y (get-in grid [y x]))
    (set @visited)))

(defn territories [grid]
  (let [width (count (first grid))
        height (count grid)]
    (loop [x 0
           y 0
           territories {}]
      (if (>= x width)
        territories
        (recur (inc x)
               (if (= x width) 0 y)
               (if (and (= (get-in grid [y x]) :empty)
                        (not (contains? territories [x y])))
                 (assoc territories [x y] (territory grid [x y]))
                 territories)))))))