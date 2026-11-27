(ns queen-attack)

(defn board-string []
  (let [board (vec (repeat 8 (vec (repeat 8 "."))))]
    (assoc-in board [3 2] "W")
    (assoc-in board [6 5] "B")))

(defn can-attack [white black]
  (let [[wx wy] white
        [bx by] black]
    (or (= wx bx)                  ; same row
        (= wy by)                  ; same column
        (= (Math/abs (- wx bx)) (Math/abs (- wy by))) ; same diagonal
        (= (+ wx wy) (+ bx by))))) ; same anti-diagonal