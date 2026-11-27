(ns go-counting)

(defn territory [grid [x y]]
  (let [rows (count grid)
        cols (count (first grid))
        in-bounds? (fn [[x y]] (and (>= x 0) (< x rows) (>= y 0) (< y cols)))
        neighbors [[0 1] [1 0] [0 -1] [-1 0]]
        get-cell (fn [[x y]] (get-in grid [x y]))
        player (get-cell [x y])
        empty? #(= % \space)
        same-player? #(= % player)
        opposite-player? #(and (not (empty? %)) (not (same-player? %)))
        visited (atom #{})
        find-territory (fn find-territory [[x y]]
                         (when (and (in-bounds? [x y])
                                    (not (contains? @visited [x y])))
                           (swap! visited conj [x y])
                           (if (empty? (get-cell [x y]))
                             (cons [x y] (mapcat find-territory (map #(map + [x y] %) neighbors)))
                             (when (opposite-player? (get-cell [x y]))
                               :opposite))))]
    (let [result (find-territory [x y])]
      (if (some #{:opposite} result)
        {:owner nil :territory []}
        {:owner player :territory (remove #{:opposite} result)}))))

(defn territories [grid]
  (let [rows (count grid)
        cols (count (first grid))
        all-coords (for [x (range rows) y (range cols)] [x y])
        empty-coords (filter #(= (get-in grid %) \space) all-coords)
        territory-results (map #(territory grid %) empty-coords)
        grouped-results (group-by :owner territory-results)
        format-result (fn [[owner territories]] [owner (map :territory territories)])]
    (into {} (map format-result grouped-results))))