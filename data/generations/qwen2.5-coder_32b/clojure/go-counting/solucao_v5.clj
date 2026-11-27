(ns go-counting)

(defn territory [grid [x y]]
  (let [rows (count grid)
        cols (count (first grid))
        in-bounds? (fn [[x y]] (and (>= x 0) (< x rows) (>= y 0) (< y cols)))
        get-cell (fn [[x y]] (when (in-bounds? [x y]) (nth (nth grid x) y)))
        opposite-color (fn [color] (case color \O \X \X \O nil))
        empty? (fn [cell] (= cell \space))
        same-color? (fn [cell color] (= cell color))
        neighbors [[0 1] [1 0] [0 -1] [-1 0]]
        find-territory (fn find-territory [pos visited]
                         (let [cell (get-cell pos)]
                           (cond
                             (or (visited pos) (nil? cell)) [visited nil]
                             (same-color? cell (get-cell [x y])) [visited nil]
                             (empty? cell) (reduce (fn [[visited territory] dir]
                                                     (let [new-pos [(+ (first pos) (first dir)) (+ (second pos) (second dir))]
                                                           [visited (or territory (find-territory new-pos (conj visited pos)))]))
                                                   [visited nil]
                                                   neighbors)
                             :else [visited (opposite-color cell)])))]
    (let [[visited color] (find-territory [x y] #{})]
      (when (and color (every? empty? (map get-cell visited)))
        {:owner color :territory visited}))))

(defn territories [grid]
  (let [rows (count grid)
        cols (count (first grid))
        all-positions (for [x (range rows) y (range cols)] [x y])
        find-territories (fn [positions territories]
                           (if (empty? positions)
                             territories
                             (let [pos (first positions)
                                   cell (nth (nth grid (first pos)) (second pos))]
                               (if (empty? cell)
                                 (let [terr (territory grid pos)]
                                   (if terr
                                     (recur (remove #(contains? (:territory terr) %) positions)
                                            (assoc territories (:owner terr) (concat (get territories (:owner terr) []) (:territory terr))))
                                     (recur (rest positions) territories)))
                                 (recur (rest positions) territories))))]
    (find-territories all-positions {})))