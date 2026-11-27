(ns go-counting)

(defn- in-bounds? [grid [x y]]
  (and (>= x 0) (< x (count grid))
       (>= y 0) (< y (count (first grid)))))

(defn- neighbors [[x y]]
  [[(dec x) y] [(inc x) y] [x (dec y)] [x (inc y)]])

(defn- same-player? [grid [x1 y1] [x2 y2]]
  (= (get-in grid [x1 y1]) (get-in grid [x2 y2])))

(defn- territory-helper [grid visited [x y] player]
  (if (or (not (in-bounds? grid [x y]))
          (not= (get-in grid [x y]) \ )
          (contains? visited [x y]))
    [visited []]
    (let [new-visited (conj visited [x y])
          [new-visited' territory] (reduce (fn [[visited' territory'] neighbor]
                                            (let [[visited'' territory''] (territory-helper grid visited' neighbor player)]
                                              [visited'' (concat territory'' territory'')]))
                                          [new-visited []]
                                          (neighbors [x y]))]
      (if (every? (fn [neighbor] (or (same-player? grid [x y] neighbor)
                                      (contains? new-visited' neighbor)))
                  (neighbors [x y]))
        [new-visited' (conj territory [x y])]
        [new-visited' territory]))))

(defn territory [grid [x y]]
  (let [player (get-in grid [x y])]
    (if (not= player \ )
      []
      (second (territory-helper grid #{} [x y] player)))))

(defn territories [grid]
  (let [height (count grid)
        width (count (first grid))]
    (reduce (fn [acc [x y]]
              (let [terr (territory grid [x y])]
                (if (seq terr)
                  (assoc acc [x y] terr)
                  acc)))
              {}
              (for [x (range height) y (range width)] [x y]))))