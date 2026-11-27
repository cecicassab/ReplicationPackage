(ns resistor-color-trio)

(defn resistor-label
  "Returns the resistor label based on the given color bands."
  [colors]
  (let [color-values {"black" 0 "brown" 1 "red" 2 "orange" 3 "yellow" 4 "green" 5 "blue" 6 "violet" 7 "grey" 8 "white" 9}
        main-value (Integer/parseInt (str (color-values (colors 0)) (color-values (colors 1))))
        zeros (color-values (colors 2))
        resistance (* main-value (Math/pow 10 zeros))]
    (cond
      (< resistance 1000) (str resistance " ohms")
      :else (str (quot resistance 1000) " kiloohms"))))