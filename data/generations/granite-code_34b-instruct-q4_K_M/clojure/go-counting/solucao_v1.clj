(ns go-counting)

(defn territory [grid [x y]]
  (let [player (get-in grid [x y])
        neighbors [[(dec x) y] [(inc x) y] [x (dec y)] [x (inc y)]]]
    (if (not= player \_)
      #{[x y]}
      (apply clojure.set/union (map #(territory grid %) (filter #(and (<= 0 (first %) (dec (count grid))) (<= 0 (second %) (dec (count (first grid))))) neighbors))))))

(defn territories [grid]
  (let [territories (apply clojure.set/union (map #(apply territory grid %) (for [x (range (count grid)) y (range (count (first grid)))] [x y])))]
    (apply hash-map (for [player [\b \w]] [player (count (filter #(= player (get-in grid %)) territories))]))))