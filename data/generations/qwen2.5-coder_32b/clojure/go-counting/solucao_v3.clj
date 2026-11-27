(ns go-counting)

(defn territory [grid [x y]]
  (let [rows (count grid)
        cols (count (first grid))
        in-bounds? (fn [[i j]] (and (>= i 0) (< i rows) (>= j 0) (< j cols)))
        neighbors [[0 1] [1 0] [0 -1] [-1 0]]
        explore (fn [pos visited]
                  (let [current (get-in grid pos)]
                    (cond
                      (contains? visited pos) visited
                      (not (in-bounds? pos)) visited
                      (= current \O) (reduce explore (conj visited pos) (map #(map + pos %) neighbors))
                      :else (conj visited pos))))
        visited (explore [x y] #{})
        border (filter #(not= (get-in grid %) \O) visited)
        owner (first (distinct (map #(get-in grid %) border)))]
    (if (and owner (not= owner \ ))
      {:owner owner :territory visited}
      {:owner nil :territory visited})))

(defn territories [grid]
  (let [rows (count grid)
        cols (count (first grid))
        all-positions (for [x (range rows) y (range cols)] [x y])
        empty-positions (filter #(= (get-in grid %) \ ) all-positions)
        find-territory (fn [pos territories]
                         (let [terr (territory grid pos)]
                           (if (:owner terr)
                             (update territories (:owner terr) (fn [ts] (clojure.set/union ts (:territory terr))))
                             territories)))
        initial-territories {:B #{}, :W #{}}]
    (reduce find-territory initial-territories empty-positions)))