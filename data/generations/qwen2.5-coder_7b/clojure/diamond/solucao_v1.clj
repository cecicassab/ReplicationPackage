(ns diamond)

(defn diamond
  "Returns a diamond shape pattern for the given letter."
  [letter]
  (let [n (- (int letter) (int \A))]
    (mapcat
     (fn [i]
       (let [width (+ (* 2 i) 1)
             spaces (/ (- n i) 2)]
         (str (apply str (repeat spaces \space))
              (apply str (take width (map char (range (int \A) (+ (int letter) 1)))))
              (apply str (take width (map char (range (- (int letter) 1) (int \A) -1))))
              (apply str (repeat spaces \space))
              "\n")))
     (range 0 (inc n)))
     (range (dec n) -1 -1))))