(ns go-counting)

(defn- in-bounds? [grid [x y]]
  (and (>= x 0) (< x (count grid))
       (>= y 0) (< y (count (first grid)))))

(defn- neighbors [[x y]]
  [[(dec x) y] [(inc x) y] [x (dec y)] [x (inc y)]])

(defn- same-group? [grid [x y] [x' y']]
  (and (in-bounds? grid [x' y'])
       (= (get-in grid [x y]) (get-in grid [x' y']))))

(defn- group [grid [x y] seen]
  (if (or (not (in-bounds? grid [x y]))
          (contains? seen [x y])
          (= (get-in grid [x y]) \.))
    seen
    (let [new-seen (conj seen [x y])]
      (reduce (fn [acc neighbor]
                (if (same-group? grid [x y] neighbor)
                  (group grid neighbor acc)
                  acc))
              new-seen
              (neighbors [x y])))))

(defn- territory [grid [x y]]
  (if (or (not (in-bounds? grid [x y]))
          (not= (get-in grid [x y]) \.))
    nil
    (group grid [x y] #{})))

(defn territories [grid]
  (let [all-coordinates (for [x (range (count grid))
                             y (range (count (first grid)))]
                          [x y])]
    (reduce (fn [acc [x y]]
              (let [terr (territory grid [x y])]
                (if terr
                  (assoc acc terr (get-in grid [x y]))
                  acc)))
            {}
            all-coordinates)))