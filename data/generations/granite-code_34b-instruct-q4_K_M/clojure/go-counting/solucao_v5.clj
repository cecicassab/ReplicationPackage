(ns go-counting)

(defn territory [grid [x y]]
  (let [player (get-in grid [x y])
        neighbors [[(dec x) y] [(inc x) y] [x (dec y)] [x (inc y)]]]
    (if (not= player \_)
      #{[x y]}
      (set/union
        #{[x y]}
        (apply clojure.set/union (map #(territory grid %) neighbors))))))

(defn territories [grid]
  (let [size (count grid)
        points (for [x (range size) y (range size)] [x y])]
    (apply clojure.set/union (map #(territory grid %) points))))