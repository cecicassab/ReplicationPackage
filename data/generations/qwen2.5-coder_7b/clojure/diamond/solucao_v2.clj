(ns diamond)

(defn diamond
  "Returns a diamond shape pattern for the given letter."
  [letter]
  (let [n (- (int letter) (int \A))]
    (map #(apply str (interleave (repeat (/ % 2) \space) (map #(char (+ \A %)) (range (/ % 2))) (repeat (/ % 2) \space))))
         (concat (range 0 (* n 2) 2) (range (* n 2) -1 -2)))))