(ns go-counting)

(defn territory [grid [x y]]
  (let [rows (count grid)
        cols (count (first grid))
        in-bounds? (fn [[i j]] (and (>= i 0) (< i rows) (>= j 0) (< j cols)))
        neighbors [[0 1] [1 0] [0 -1] [-1 0]]
        explore (fn [pos visited]
                  (let [current (get-in grid pos)]
                    (cond
                      (or (not (in-bounds? pos)) (visited pos)) [visited nil]
                      (= current \O) [visited nil]
                      (= current \.) (reduce (fn [[v t] n]
                                              (let [new-pos [(+ (first pos) (first n)) (+ (second pos) (second n))]
                                                    [new-visited new-territory] (explore new-pos v)]
                                                [new-visited (if (nil? new-territory) t new-territory)]))
                                            [visited (first pos)]
                                            neighbors)
                      :else [visited current])))]
    (let [[visited territory-player] (explore [x y] #{})]
      (if territory-player
        {:owner territory-player :territory (set (filter #(= (get-in grid %) \.) visited))}
        {:owner nil :territory #{}}))))

(defn territories [grid]
  (let [rows (count grid)
        cols (count (first grid))
        all-positions (for [x (range rows) y (range cols)] [x y])
        empty-positions (filter #(= (get-in grid %) \.) all-positions)
        distinct-territories (reduce (fn [acc pos]
                                      (let [terr (territory grid pos)]
                                        (if (:owner terr)
                                          (update acc (:owner terr) (fn [t] (clojure.set/union t (:territory terr))))
                                          acc)))
                                    {}
                                    empty-positions)]
    distinct-territories))