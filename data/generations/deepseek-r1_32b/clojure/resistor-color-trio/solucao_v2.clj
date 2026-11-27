(defn resistor-label [colors]
  (let [color-map {"black" 0, "brown" 1, "red" 2, "orange" 3, "yellow" 4, "green" 5, "blue" 6, "violet" 7, "grey" 8, "white" 9}
        [c1 c2 c3] colors
        digit1 (color-map c1)
        digit2 (color-map c2)
        multiplier (color-map c3)
        main-value (+ (* digit1 10) digit2)
        total-ohms (* main-value (Math/pow 10 multiplier))]
    (let [factors [[1e9 "gigaohms"] [1e6 "megaohms"] [1e3 "kiloohms"] [1 "ohms"]]]
      (loop [[factor suffix] factors]
        (if (>= total-ohms factor)
          (let [value (/ total-ohms factor)]
            (let [formatted-value (if (== value (int value))
                                    (str (int value))
                                    (str value))]
              (str formatted-value " " suffix)))
          (recur (rest factors)))))))