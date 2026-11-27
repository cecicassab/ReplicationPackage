(ns resistor-color-trio)

(defn resistor-label
  "Returns the resistor label based on the given color bands."
  [colors]
  (let [color-codes {\black 0 \brown 1 \red 2 \orange 3 \yellow 4 \green 5 \blue 6 \violet 7 \grey 8 \white 9}
        ohms (apply str (interpose "" (map #(str (color-codes %)) colors)))
        zeros (apply str (interpose "" (map #(str (color-codes %)) (drop 2 colors))))
        ohms-with-zeros (str ohms (apply str (repeat (Integer/parseInt zeros) "0")))]
    (cond
      (and (<= 4 (count ohms-with-zeros)) (< (Integer/parseInt ohms-with-zeros) 1000)) (str ohms-with-zeros " ohms")
      (and (<= 7 (count ohms-with-zeros)) (< (Integer/parseInt ohms-with-zeros) 1000000)) (str (/ (Integer/parseInt ohms-with-zeros) 1000) " kiloohms")
      (and (<= 10 (count ohms-with-zeros)) (< (Integer/parseInt ohms-with-zeros) 1000000000)) (str (/ (Integer/parseInt ohms-with-zeros) 1000000) " megohms")
      :else "invalid input")))