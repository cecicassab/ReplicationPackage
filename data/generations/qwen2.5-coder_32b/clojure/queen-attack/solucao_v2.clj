(ns queen-attack)

(defn board-string []
  (let [board (vec (repeat 8 (vec (repeat 8 \.))))]
    (clojure.string/join "\n"
      (map (fn [row]
             (clojure.string/join " " row))
           board))))

(defn can-attack [queen1 queen2]
  (let [[x1 y1] queen1
        [x2 y2] queen2]
    (or (= x1 x2)
        (= y1 y2)
        (= (Math/abs (- x1 x2)) (Math/abs (- y1 y2))))))