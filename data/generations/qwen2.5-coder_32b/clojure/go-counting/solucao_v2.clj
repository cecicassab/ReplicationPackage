(ns go-counting)

(defn territory [grid [x y]]
  (let [rows (count grid)
        cols (count (first grid))
        in-bounds? (fn [[x y]] (and (>= x 0) (< x rows) (>= y 0) (< y cols)))
        get-cell (fn [[x y]] (when (in-bounds? [x y]) (nth (nth grid x) y)))
        opposite-color (fn [color] (if (= color \O) \X \O))
        empty? (fn [cell] (= cell \space))
        same-color? (fn [cell color] (= cell color))
        neighbors [[0 1] [1 0] [0 -1] [-1 0]]
        find-territory (fn find-territory [pos visited]
                         (let [cell (get-cell pos)]
                           (cond
                             (nil? cell) [visited nil]
                             (same-color? cell (get-cell [x y])) [visited cell]
                             (empty? cell) (reduce (fn [[visited color] neighbor]
                                                     (let [new-pos [(+ (first pos) (first neighbor))
                                                                   (+ (second pos) (second neighbor))]
                                                           [new-visited new-color] (if (contains? visited new-pos)
                                                                                   [visited color]
                                                                                   (find-territory new-pos (conj visited new-pos)))]
                                                       (if (and (nil? color) (nil? new-color))
                                                         [new-visited nil]
                                                         (if (and color new-color (not= color new-color))
                                                           [visited nil]
                                                           [new-visited (or color new-color)])))
                                                   [visited nil]
                                                   neighbors)
                             :else [visited nil])))]
    (let [[visited color] (find-territory [x y] #{})]
      (if (and color (every? #(same-color? (get-cell %) color) (filter in-bounds? (map #(map + [x y] %) neighbors))))
        [visited color]
        [visited nil]))))

(defn territories [grid]
  (let [rows (count grid)
        cols (count (first grid))
        all-positions (for [x (range rows) y (range cols)] [x y])
        empty-positions (filter #(= (get-cell grid %) \space) all-positions)
        find-territories (fn find-territories [positions territories]
                           (if (empty? positions)
                             territories
                             (let [[visited color] (territory grid (first positions))]
                               (if color
                                 (recur (remove visited positions) (assoc territories color (clojure.set/union (get territories color #{}) visited)))
                                 (recur (rest positions) territories))))]
    (find-territories empty-positions {})))