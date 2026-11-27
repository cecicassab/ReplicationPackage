(ns queen-attack)

(defn board-string [white-queen black-queen]
  (let [rows (range 8)
        cols (range 8)
        white-row (first white-queen)
        white-col (second white-queen)
        black-row (first black-queen)
        black-col (second black-queen)
        board (for [row rows
                    col cols]
                (cond
                  (and (= row white-row) (= col white-col)) "W"
                  (and (= row black-row) (= col black-col)) "B"
                  (or (= row white-row) (= col white-col) (= (Math/abs (- row white-row)) (Math/abs (- col white-col)))) "-" " "))]
    (clojure.string/join "\n" (map clojure.string/join board))))

(defn can-attack [white-queen black-queen]
  (let [white-row (first white-queen)
        white-col (second white-queen)
        black-row (first black-queen)
        black-col (second black-queen)]
    (or (= white-row black-row)
        (= white-col black-col)
        (= (Math/abs (- white-row black-row)) (Math/abs (- white-col black-col))))))