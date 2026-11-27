(ns go-counting)

(defn territory [grid [x y]]
  (let [rows (count grid)
        cols (count (first grid))
        directions [[0 1] [1 0] [0 -1] [-1 0]]
        in-bounds? (fn [[nx ny]] (and (>= nx 0) (< nx rows) (>= ny 0) (< ny cols)))
        is-empty? (fn [[nx ny]] (= (get-in grid [nx ny]) " "))
        is-occupied? (fn [[nx ny]] (not= (get-in grid [nx ny]) " "))
        is-territory? (fn [[nx ny]] (or (is-empty? [nx ny]) (is-occupied? [nx ny])))
        territory-helper (fn territory-helper [visited [nx ny]]
                           (if (or (visited [nx ny]) (not (is-territory? [nx ny])))
                             visited
                             (reduce territory-helper (conj visited [nx ny]) (mapv #(mapv + [nx ny] %) directions)))))
        territory (territory-helper #{} [x y])]
    territory))

(defn territories [grid]
  (let [rows (count grid)
        cols (count (first grid))
        visited (atom #{})
        territory-helper (fn territory-helper [x y]
                           (if (visited [x y])
                             visited
                             (let [territory (territory grid [x y])]
                               (reduce territory-helper territory visited))))
        all-territories (reduce territory-helper (range rows) (range cols))]
    (reduce (fn [acc [x y]] (assoc acc [x y] (territory grid [x y]))) {} all-territories)))