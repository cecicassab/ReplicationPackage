(ns diamond)

(defn diamond
  "Returns a diamond shape pattern for the given letter."
  [letter]
  (let [n (- (int letter) (int \A))
        rows (for [i (range (inc n))]
               (let [c (char (+ i (int \A)))
                     spaces (str (apply str (repeat (- n i) \ )))
                     middle (if (= i 0) "A" (str c (apply str (repeat (* 2 (- n i)) \ )) c))]
                 (str spaces middle spaces)))]
    (concat rows (drop-last (reverse rows)))))