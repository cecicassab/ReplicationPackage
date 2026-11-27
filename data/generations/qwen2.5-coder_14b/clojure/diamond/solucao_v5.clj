(ns diamond)

(defn diamond
  "Returns a diamond shape pattern for the given letter."
  [letter]
  (let [n (- (int letter) (int \A))
        rows (for [i (range (inc n))]
               (let [char (char (+ i (int \A)))
                     spaces (str (apply str (repeat (- n i) \ )))
                     middle (if (= i 0) "" (str char (apply str (repeat (* 2 (- n i 1)) \ )) char))]
                 (str spaces middle spaces)))]
    (concat rows (drop-last (reverse rows)))))