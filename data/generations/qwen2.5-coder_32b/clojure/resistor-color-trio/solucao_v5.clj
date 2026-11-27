(ns resistor-color-trio)

(defn resistor-label
  "Returns the resistor label based on the given color bands."
  [colors]
  (let [color-values {"black" 0 "brown" 1 "red" 2 "orange" 3 "yellow" 4
                      "green" 5 "blue" 6 "violet" 7 "grey" 8 "white" 9}
        [first-color second-color third-color] colors
        main-value (+ (* 10 (color-values first-color)) (color-values second-color))
        zeros (color-values third-color)
        resistance (* main-value (Math/pow 10 zeros))]
    (cond
      (>= resistance 1000) (str (/ resistance 1000) " kiloohms")
      :else (str resistance " ohms"))))