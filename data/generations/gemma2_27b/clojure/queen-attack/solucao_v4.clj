(ns queen-attack)

(defn board-string [] 
      (apply str (repeat 8 (apply str (repeat 8 ".")))))

(defn can-attack [white black]
  (let [[wx wy] (map #(dec %) white)
        [bx by] (map #(dec %) black)]
    (or (= wx bx)  ;; same column
        (= wy by)  ;; same row
        (= (- wy by) (- wx bx))))) ;; same diagonal