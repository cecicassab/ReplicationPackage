(ns go-counting)

(defn territory [grid [x y]]
  (let [player (get-in grid [x y])
        neighbors [[(dec x) y] [(inc x) y] [x (dec y)] [x (inc y)]]]
    (if (not= player \_)
      #{[x y]}
      (apply clojure.set/union (map #(territory grid %) (filter #(and (>= (first %) 0)
                                                                   (< (first %) (count grid))
                                                                   (>= (second %) 0)
                                                                   (< (second %) (count grid)))
                                                             neighbors))))))

(defn territories [grid]
  (let [territories (map #(apply territory grid %) (for [x (range (count grid)) y (range (count grid))] [x y]))]
    (zipmap (distinct (map #(get-in grid %) (filter #(= (get-in grid %) \_) (for [x (range (count grid)) y (range (count grid))] [x y])))) territories)))