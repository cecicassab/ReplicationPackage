(ns resistor-color-trio)

(defn resistor-label
  "Returns the resistor label based on the given color bands."
  [colors]
  (let [color-values {"black" 0 "brown" 1 "red" 2 "orange" 3 "yellow" 4
                     "green" 5 "blue" 6 "violet" 7 "grey" 8 "white" 9}
        [first-digit second-digit multiplier] colors
        value (+ (* (color-values first-digit) 10) (color-values second-digit))
        zeros (color-values multiplier)
        ohms (* value (Math/pow 10 zeros))]
    (cond
      (>= ohms 1000000) (str (int (/ ohms 1000000)) " megaohms")
      (>= ohms 1000) (str (int (/ ohms 1000)) " kiloohms")
      :else (str ohms " ohms"))))