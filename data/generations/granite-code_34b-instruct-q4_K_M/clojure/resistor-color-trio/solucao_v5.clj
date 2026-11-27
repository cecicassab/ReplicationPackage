(ns resistor-color-trio)

(defn resistor-label
  "Returns the resistor label based on the given color bands."
  [colors]
  (let [color-code {"black" 0 "brown" 1 "red" 2 "orange" 3 "yellow" 4 "green" 5 "blue" 6 "violet" 7 "grey" 8 "white" 9}
        ohms (first (map #(* (color-code %1) (Math/pow 10 %2)) (take 2 colors) (range (count (take 2 colors)))))
        prefix (case (last colors)
                 "black" ""
                 "brown" "kilo"
                 "red" "mega"
                 "orange" "giga"
                 "yellow" "tera"
                 "green" "peta"
                 "blue" "exa"
                 "violet" "zetta"
                 "grey" "yotta")]
    (str ohms " " prefix "ohms")))