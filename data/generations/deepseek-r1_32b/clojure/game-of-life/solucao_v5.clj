(ns game-of-life)

(defn tick
  "Returns the next generation of the cells."
  [cells]
  (let [rows (count cells)
        cols (count (first cells))]
    (letfn [(count-live-neighbors [i j]
              (reduce +
                (for [di [-1 0 1]
                      dj [-1 0 1]
                      :when (not (and (= di 0) (= dj 0)))]
                  (let [ni (+ i di)
                        nj (+ j dj)]
                    (if (and (>= ni 0) (< ni rows) (>= nj 0) (< nj cols))
                      (get-in cells [ni nj])
                      0)))))]
      (vec (for [i (range rows)]
             (vec (for [j (range cols)]
                    (let [current (get-in cells [i j])
                          count (count-live-neighbors i j)]
                      (if (== current 1)
                        (if (or (== count 2) (== count 3)) 1 0)
                        (if (== count 3) 1 0)))))))))))