(ns go-counting)

(defn territory [grid [x y]]
  (let [rows (count grid)
        cols (count (first grid))]
    (if (or (< x 0) (>= x rows) (< y 0) (>= y cols))
      :out-of-bounds
      (let [current (get-in grid [x y])]
        (if (or (= current "O") (= current "I"))
          :not-empty
          (let [neighbors (filter (fn [[nx ny]] (and (>= nx 0) (< nx rows) (>= ny 0) (< ny cols)))
                                  [[(dec x) y] [(inc x) y] [x (dec y)] [x (inc y)]]))
                neighbor-types (map (fn [[nx ny]] (get-in grid [nx ny])) neighbors)]
            (if (every? #{current "O"} neighbor-types)
              :territory
              :not-territory)))))))

(defn territories [grid]
  (let [rows (count grid)
        cols (count (first grid))]
    (for [x (range rows)
          y (range cols)]
      [x y (territory grid [x y])])))