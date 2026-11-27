(ns resistor-color-trio)

(defn resistor-label
  "Returns the resistor label based on the given color bands."
  [colors]
  (let [color-codes {\black 0 \brown 1 \red 2 \orange 3 \yellow 4 \green 5 \blue 6 \violet 7 \grey 8 \white 9}
        value (apply str (map #(str (color-codes %)) (take 2 colors)))
        zeros (color-codes (last colors))
        ohms (Integer/parseInt (str value (apply str (repeat zeros "0"))))
        prefix (cond
                 (< ohms 1000) ""
                 (< ohms 1000000) "kilo"
                 (< ohms 1000000000) "mega"
                 :else "giga")]
    (str ohms " " prefix "ohms")))