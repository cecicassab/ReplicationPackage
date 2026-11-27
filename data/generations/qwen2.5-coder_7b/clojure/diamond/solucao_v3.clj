(ns diamond)

(defn diamond
  "Returns a diamond shape pattern for the given letter."
  [letter]
  (let [n (- (int letter) (int \A))]
    (mapcat
     (fn [i]
       (let [width (* 2 n + 1)
             spaces (repeat (- n (Math/abs (- i n))) \space)
             letter-char (char (+ (int \A) i))]
         (concat spaces (repeat (if (zero? i) 1 (+ 2 (* 2 i))) letter-char) spaces)))
     (range (- n) (inc n)))))