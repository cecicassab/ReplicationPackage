(ns go-counting)

(defn territory [grid [x y]]
  (let [rows (count grid)
        cols (count (first grid))
        directions [[0 1] [1 0] [0 -1] [-1 0]]
        in-bounds? (fn [[nx ny]] (and (>= nx 0) (< nx rows) (>= ny 0) (< ny cols)))
        is-empty? (fn [[nx ny]] (= (get-in grid [nx ny]) " "))
        is-occupied? (fn [[nx ny]] (not= (get-in grid [nx ny]) " "))
        is-opponent? (fn [[nx ny]] (and (is-occupied? [nx ny]) (not= (get-in grid [nx ny]) (get-in grid [x y]))))
        is-visited? (fn [[nx ny]] (get-in visited [nx ny]))
        visit [nx ny]
        (assoc visited [nx ny] true)]
    (loop [stack [[x y]]
           visited {}]
      (if (empty? stack)
        visited
        (let [[cx cy] (first stack)
              stack (rest stack)]
          (if (or (is-visited? [cx cy]) (is-opponent? [cx cy]))
            (recur stack visited)
            (recur (concat stack (filter in-bounds? (map #(vector (+ cx %1) (+ cy %2)) directions)))
                   (visit cx cy))))))))

(defn territories [grid]
  (let [rows (count grid)
        cols (count (first grid))
        visited (reduce (fn [acc [x y]] (assoc acc [x y] false)) (into {} (for [x (range rows) y (range cols)] [x y])) grid)
        territory-fn (fn [[x y]]
                        (if (and (is-empty? [x y]) (not (is-visited? [x y])))
                          (territory grid [x y])
                          {}))]
    (reduce merge (map territory-fn (for [x (range rows) y (range cols)] [x y])))))