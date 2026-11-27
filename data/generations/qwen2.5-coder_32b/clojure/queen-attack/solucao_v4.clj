(ns queen-attack)

(defn board-string []
  (let [board (vec (repeat 8 (vec (repeat 8 \.))))]
    (clojure.string/join "\n" (map #(clojure.string/join " " %) board))))

(defn can-attack [white black]
  (let [[wx wy] white
        [bx by] black]
    (or (= wx bx)
        (= wy by)
        (= (Math/abs (- wx bx)) (Math/abs (- wy by))))))