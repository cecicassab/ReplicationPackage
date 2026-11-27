(ns go-counting)

(defn- in-bounds? [grid [x y]]
  (and (>= x 0) (< x (count grid))
       (>= y 0) (< y (count (first grid)))))

(defn- neighbors [[x y]]
  [[(dec x) y] [(inc x) y] [x (dec y)] [x (inc y)]])

(defn- same-player? [grid [x y] player]
  (let [cell (get-in grid [x y])]
    (or (= cell player) (= cell \.))))

(defn- territory-helper [grid [x y] player visited]
  (if (or (not (in-bounds? grid [x y]))
          (contains? visited [x y])
          (not (same-player? grid [x y] player)))
    [visited []]
    (let [new-visited (conj visited [x y])
          [new-visited' territory] (reduce (fn [[visited' territory'] neighbor]
                                            (let [[visited'' territory''] (territory-helper grid neighbor player visited')]
                                              [(into visited'' visited'), (into territory'' territory')]))
                                          [new-visited []]
                                          (neighbors [x y]))]
      [new-visited' (conj territory [x y])])))

(defn territory [grid [x y]]
  (let [player (get-in grid [x y])]
    (if (or (not= player \.)
            (not (in-bounds? grid [x y])))
      []
      (second (territory-helper grid [x y] player #{})))))

(defn territories [grid]
  (let [height (count grid)
        width (count (first grid))]
    (reduce (fn [acc [x y]]
              (let [cell (get-in grid [x y])]
                (if (and (= cell \.)
                         (not (some (fn [[visited _]] (contains? visited [x y])) acc)))
                  (let [terr (territory grid [x y])]
                    (if (seq terr)
                      (conj acc [(set terr) cell])
                      acc))
                  acc)))
              [] (for [x (range height) y (range width)] [x y]))))