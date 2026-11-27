(ns go-counting)

(defn territory [grid [x y]]
  (let [rows (count grid)
        cols (count (first grid))
        directions [[0 1] [1 0] [0 -1] [-1 0]]
        in-bounds? (fn [[nx ny]] (and (>= nx 0) (< nx rows) (>= ny 0) (< ny cols)))
        is-territory? (fn [nx ny player]
                        (and (in-bounds? [nx ny])
                             (or (= (get-in grid [nx ny]) player)
                                 (= (get-in grid [nx ny]) " "))))
        flood-fill [player visited]
        (fn [x y]
          (if (is-territory? x y player)
              (let [new-visited (conj visited [x y])]
                (reduce (fn [v [dx dy]] (flood-fill player v (+ x dx) (+ y dy))) new-visited directions))
              visited))]
    (flood-fill (get-in grid [x y]) #{[x y]})))

(defn territories [grid]
  (let [rows (count grid)
        cols (count (first grid))
        players (into #{} (remove #{nil " "} (flatten grid)))]
    (reduce (fn [acc player]
              (reduce (fn [acc [x y]]
                        (if (and (is-territory? x y player) (not (contains? acc [x y])))
                          (assoc acc [x y] (territory grid [x y]))
                          acc))
                      acc
                      (for [x (range rows) y (range cols)] [x y])))
            acc
            players))
            {} grid)))