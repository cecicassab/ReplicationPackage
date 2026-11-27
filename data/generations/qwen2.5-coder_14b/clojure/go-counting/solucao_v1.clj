(ns go-counting)

(defn- in-bounds? [grid [x y]]
  (and (>= x 0) (< x (count grid))
       (>= y 0) (< y (count (first grid)))))

(defn- neighbors [[x y]]
  [[(dec x) y] [(inc x) y] [x (dec y)] [x (inc y)]])

(defn- same-player? [grid [x y] player]
  (let [cell (get-in grid [x y])]
    (or (= cell player) (and (= cell \.) (not (in-bounds? grid [x y]))))))

(defn- explore-territory [grid [x y] player visited]
  (if (or (not (in-bounds? grid [x y]))
          (contains? visited [x y])
          (not (same-player? grid [x y] player)))
    visited
    (reduce (fn [acc neighbor]
              (explore-territory grid neighbor player acc))
            (conj visited [x y])
            (neighbors [x y]))))

(defn territory [grid [x y]]
  (let [player (get-in grid [x y])]
    (if (or (not player) (not= player \.))
      nil
      (explore-territory grid [x y] player #{}))))

(defn territories [grid]
  (let [height (count grid)
        width (count (first grid))]
    (reduce-kv (fn [acc x row]
                 (reduce-kv (fn [acc y cell]
                             (if (and (= cell \.)
                                      (not (some #(= % [x y]) (acc :black)))
                                      (not (some #(= % [x y]) (acc :white)))))
                               (let [territory (territory grid [x y])]
                                 (if (every? #(= (get-in grid %) \B) territory)
                                   (update acc :black conj territory)
                                   (update acc :white conj territory)))
                               acc))
                           acc
                           row))
               {:black [] :white []}
               grid)))