(ns go-counting)

(defn territory [grid [x y]]
  (let [rows (count grid)
        cols (count (first grid))
        directions [[0 1] [1 0] [0 -1] [-1 0]]
        in-bounds? (fn [[nx ny]] (and (>= nx 0) (< nx rows) (>= ny 0) (< ny cols)))
        is-territory? (fn [nx ny] (or (= (get-in grid [nx ny]) "O") (territory grid [nx ny])))
        flood-fill [nx ny visited]
          (if (and (in-bounds? [nx ny]) (not (contains? visited [nx ny])) (is-territory? nx ny))
            (let [new-visited (conj visited [nx ny])]
              (reduce (fn [acc dir] (flood-fill (+ nx (first dir)) (+ ny (second dir)) acc)) new-visited directions))
            visited))]
    (flood-fill x y #{})))

(defn territories [grid]
  (let [rows (count grid)
        cols (count (first grid))
        visited (atom #{})
        count-territory (fn [x y]
                          (when (and (in-bounds? [x y]) (not (contains? @visited [x y])) (= (get-in grid [x y]) "I"))
                            (let [territory-stones (territory grid [x y])]
                              (swap! visited into territory-stones)
                              (count territory-stones))))]
    (reduce + (map count-territory (for [x (range rows) y (range cols)] [x y])))))