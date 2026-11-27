(ns diamond)

(defn diamond
  "Returns a diamond shape pattern for the given letter."
  [letter]
  (let [alpha (map char (range 65 (inc (int letter))))
        n (count alpha)
        spaces (fn [i] (apply str (repeat i \·)))
        line (fn [i] (str (spaces (- n i 1))
                          (nth alpha i)
                          (if (zero? i) "" (str (spaces (* 2 (- i 1))) (nth alpha i)))
                          (spaces (- n i 1))))
        top (map line (range n))
        bottom (butlast (reverse top))]
    (clojure.string/join \newline (concat top bottom))))