(ns go-counting)

(defn territory [grid [x y]]
  (let [player (get-in grid [x y])
        neighbors [[(dec x) y] [(inc x) y] [x (dec y)] [x (inc y)]]]
    (if (not= player \_)
      player
      (let [neighbor-territories (map #(territory grid %) neighbors)]
        (if (every? #(= \O %) neighbor-territories)
          player
          (apply territory grid (filter #(= \O %) neighbor-territories)))))))

(defn territories [grid]
  (let [size (count grid)]
    (apply map vector (for [x (range size)]
                        (for [y (range size)]
                          (territory grid [x y]))))))