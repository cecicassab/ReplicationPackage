(ns go-counting)

(defn- in-bounds? [grid [x y]]
  (and (>= x 0) (< x (count grid))
       (>= y 0) (< y (count (first grid)))))

(defn- neighbors [[x y]]
  [[(dec x) y] [(inc x) y] [x (dec y)] [x (inc y)]])

(defn- same-player? [grid [x y] player]
  (let [cell (get-in grid [x y])]
    (or (= cell player) (and (= cell \.) (not (empty-territory? grid [x y] player))))))

(defn- empty-territory? [grid [x y] player]
  (let [cell (get-in grid [x y])]
    (and (= cell \.)
         (every? #(same-player? grid % player) (filter #(in-bounds? grid %) (neighbors [x y]))))))

(defn- expand-territory [grid [x y] player territory]
  (if (empty-territory? grid [x y] player)
    (let [new-territory (conj territory [x y])]
      (reduce (fn [acc neighbor]
                (if (and (in-bounds? grid neighbor) (not (contains? acc neighbor)))
                  (expand-territory grid neighbor player acc)
                  acc))
              new-territory
              (neighbors [x y])))
    territory))

(defn territory [grid [x y]]
  (let [cell (get-in grid [x y])]
    (if (= cell \.)
      (expand-territory grid [x y] nil #{})
      nil)))

(defn territories [grid]
  (let [height (count grid)
        width (count (first grid))]
    (reduce (fn [acc [x y]]
              (let [cell (get-in grid [x y])]
                (if (and (= cell \.) (not (contains? acc [x y])))
                  (let [territory (territory grid [x y])]
                    (assoc acc territory (inc (get acc territory 0))))
                  acc)))
              {}
              (for [x (range height) y (range width)] [x y]))))