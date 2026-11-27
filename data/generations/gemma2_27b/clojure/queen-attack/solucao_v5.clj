(ns queen-attack)

(defn board-string [] 
  (apply str (repeat 8 (apply str (repeat 8 ".")))))

(defn can-attack [white-queen black-queen]
  (let [wx (first white-queen)
        wy (second white-queen)
        bx (first black-queen)
        by (second black-queen)]
    (or (= wx bx)
        (= wy by)
        (= (Math/abs (- wx bx)) (Math/abs (- wy by)))))))