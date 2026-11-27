(ns resistor-color-trio)

(defn value-of [color]
  (case color
    :black 0
    :brown 1
    :red 2
    :orange 3
    :yellow 4
    :green 5
    :blue 6
    :violet 7
    :grey 8
    :white 9
    nil))

(defn resistor-label
  "Returns the resistor label based on the given color bands."
  [colors]
  (let [main-value (+ (* 10 (value-of (first colors))) (value-of (second colors)))
        zeros (count (filter #(= :black %) (rest colors)))
        magnitude (case zeros
                    0 ""
                    1 "kilo"
                    2 "mega"
                    3 "giga"
                    nil)]
    (str main-value " " magnitude "ohms")))