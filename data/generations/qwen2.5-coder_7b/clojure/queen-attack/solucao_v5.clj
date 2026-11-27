(ns queen-attack)

(defn board-string [white-queen black-queen]
  (let [rows (vec (repeat 8 (vec (repeat 8 " ")))))
    (assoc-in rows [(:row white-queen) (:col white-queen)] "W")
    (assoc-in rows [(:row black-queen) (:col black-queen)] "B")))

(defn can-attack [white-queen black-queen]
  (let [row-diff (- (:row white-queen) (:row black-queen))
        col-diff (- (:col white-queen) (:col black-queen))]
    (or (= row-diff 0) (= col-diff 0) (= (Math/abs row-diff) (Math/abs col-diff)))))