(ns queen-attack)

(defn can-attack [pos1 pos2]
  (let [col1 (- (int (first pos1)) (int \a))
        row1 (- 8 ( (int (second pos1)) - (int \0) ))
        col2 (- (int (first pos2)) (int \a))
        row2 (- 8 ( (int (second pos2)) - (int \0) ))]
    (or (= row1 row2)
        (= col1 col2)
        (= (Math/abs (- col1 col2)) (Math/abs (- row1 row2))))))