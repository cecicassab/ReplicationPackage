(ns game-of-life)

(defn count-live-neighbors [cells x y]
  (let [rows (count cells)
        cols (count (first cells))]
    (->> (for [dx [-1 0 1]
               dy [-1 0 1]
               :when (not= dx dy 0)]
           [(+ x dx) (+ y dy)])
         (filter (fn [[nx ny]] (and (>= nx 0) (< nx rows) (>= ny 0) (< ny cols))))
         (map (fn [[nx ny]] (get-in cells [nx ny])))
         (filter #(= % 1))
         count)))

(defn tick
  "Returns the next generation of the cells."
  [cells]
  (let [rows (count cells)
        cols (count (first cells))]
    (for [x (range rows)
          y (range cols)]
      (let [live-neighbors (count-live-neighbors cells x y)
            cell (get-in cells [x y])]
        (cond
          (and (= cell 1) (or (= live-neighbors 2) (= live-neighbors 3))) 1
          (and (= cell 0) (= live-neighbors 3)) 1
          :else 0)))))

;; Example usage:
;; (tick [[0 1 0]
;;       [0 1 0]
;;       [0 1 0]])
;; => [[0 1 0]
;;     [1 1 1]
;;     [0 1 0]]