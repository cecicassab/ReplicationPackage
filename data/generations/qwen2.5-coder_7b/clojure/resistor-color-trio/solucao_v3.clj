(ns resistor-color-trio)

(defn resistor-label
  "Returns the resistor label based on the given color bands."
  [colors]
  (let [color-values {"black" 0 "brown" 1 "red" 2 "orange" 3 "yellow" 4 "green" 5 "blue" 6 "violet" 7 "grey" 8 "white" 9}
        multiplier (color-values (nth colors 2))
        main-value (+ (* (color-values (nth colors 0)) 10) (color-values (nth colors 1)))
        value (* main-value (Math/pow 10 multiplier))]
    (if (> value 999)
      (str (int (/ value 1000)) " kiloohms")
      (str value " ohms"))))