(ns resistor-color-trio)

(defn value-of-color
  "Returns the value of a single color band."
  [color]
  (case color
    "black" 0
    "brown" 1
    "red" 2
    "orange" 3
    "yellow" 4
    "green" 5
    "blue" 6
    "violet" 7
    "grey" 8
    "white" 9
    (throw (IllegalArgumentException. (str "Invalid color: " color)))))

(defn resistor-label
  "Returns the resistor label based on the given color bands."
  [colors]
  (let [main-value (+ (* 10 (value-of-color (first colors))) (value-of-color (second colors)))
        zeros (count (filter #(= "black" %) (drop 2 colors)))]
    (str main-value (apply str (repeat zeros "0")) " ohms")))