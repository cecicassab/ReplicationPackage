(ns go-counting)

(defn territory [grid [x y]]
  (let [player (get-in grid [x y])
        neighbors [[(dec x) y] [(inc x) y] [x (dec y)] [x (inc y)]]]
    (if (= player \.)
      (if (every? #(or (= (get-in grid %) player) (territory grid %)) neighbors)
        player
        \.)
      player)))

(defn territories [grid]
  (let [territory-map (into {} (for [x (range (count grid))
                                     y (range (count (get grid 0)))]
                                 [[x y] (territory grid [x y])]))]
    (apply max (vals territory-map))))