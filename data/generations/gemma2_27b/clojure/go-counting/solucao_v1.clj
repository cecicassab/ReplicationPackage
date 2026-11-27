(ns go-counting)

(defn territory [grid [x y]]
  (let [rows (count grid)
        cols (count (first grid))
        in-bounds? (fn [x y] (and (>= x 0) (< x rows) (>= y 0) (< y cols)))
        neighbors [[0 1] [1 0] [0 -1] [-1 0]]
        visited (atom #{})
        explore (fn [x y player]
                  (when (and (in-bounds? x y) (not (contains? @visited [x y])))
                    (swap! visited conj [x y])
                    (if (= (grid x y) player)
                      (doseq [[dx dy] neighbors]
                        (explore (+ x dx) (+ y dy) player))
                      true)))
    (explore x y (grid x y))))

(defn territories [grid]
  (let [rows (count grid)
        cols (count (first grid))
        visited (atom #{})
        territory-map (atom {})
        explore (fn [x y player]
                  (when (and (territory grid [x y]) (not (contains? @visited [x y])))
                    (swap! visited conj [x y])
                    (swap! territory-map assoc player (conj (get @territory-map player []) [x y]))
                    (doseq [[dx dy] [[0 1] [1 0] [0 -1] [-1 0]]]
                      (explore (+ x dx) (+ y dy) player))))
    (doseq [x (range rows)]
      (doseq [y (range cols)]
        (when (and (not= (grid x y) :empty) (not (contains? @visited [x y])))
          (explore x y (grid x y)))))
  @territory-map))