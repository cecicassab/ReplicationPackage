(ns diamond)

(defn diamond
  "Returns a diamond shape pattern for the given letter."
  [letter]
  (let [n (- (int letter) (int \A))
        spaces (fn [i] (apply str (repeat i \.)))
        line (fn [i]
               (str (spaces (- n i))
                    (char (+ (int \A) i))
                    (if (zero? i) "" (str (spaces (* 2 i)) (char (+ (int \A) i))))
                    (spaces (- n i))))
        top (map line (range (inc n)))
        bottom (butlast (reverse top))]
    (clojure.string/join \newline (concat top bottom))))