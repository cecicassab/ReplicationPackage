(ns queen-attack)

(defn board-string []
  (let [empty-row (apply str (repeat 8 "_"))
        rows (map #(if (= % 3) (clojure.string/replace-first empty-row 2 \W) %)
                 (map #(if (= % 6) (clojure.string/replace-first empty-row 5 \B) %)
                      (repeat 8 empty-row)))]
    (clojure.string/join "\n" rows)))

(defn can-attack [white black]
  (let [[wx wy] white
        [bx by] black]
    (or (= wx bx)
        (= wy by)
        (= (Math/abs (- wx bx)) (Math/abs (- wy by))))))