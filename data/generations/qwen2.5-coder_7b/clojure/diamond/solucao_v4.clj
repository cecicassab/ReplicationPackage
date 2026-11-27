(ns diamond)

(defn diamond
  "Returns a diamond shape pattern for the given letter."
  [letter]
  (let [n (- (int letter) (int \A))]
    (mapcat
     (fn [i]
       (let [width (+ (* 2 i) 1)
             spaces (/ (- n width) 2)]
         (str (apply str (repeat spaces \space))
              (apply str (map #(str (char (+ \A %))) (range i -1 -1)))
              (apply str (map #(str (char (+ \A %))) (range 1 (inc i))))
              (apply str (repeat spaces \space))
              "\n")))
     (range 0 (inc n))
     (range (dec n) -1 -1))))