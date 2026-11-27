(ns resistor-color-trio)

(defn resistor-label
  "Returns the resistor label based on the given color bands."
  [colors]
  (let [color-values {"black" 0 "brown" 1 "red" 2 "orange" 3 "yellow" 4
                     "green" 5 "blue" 6 "violet" 7 "grey" 8 "white" 9}
        [first-color second-color multiplier-color] colors
        main-value (+ (* (color-values first-color) 10)
                      (color-values second-color))
        zeros (color-values multiplier-color)
        value (* main-value (Math/pow 10 zeros))
        [prefix factor] (cond
                         (>= value 1000000) ["megaohms" 1000000]
                         (>= value 1000) ["kiloohms" 1000]
                         :else ["ohms" 1])]
    (str (int (/ value factor)) " " prefix)))