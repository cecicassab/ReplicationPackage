(ns diamond)

(defn diamond
  "Returns a diamond shape pattern for the given letter."
  [letter]
  (let [n (- (int letter) (int \A))]
    (map #(format "%*s%*s" (- n %) (char (+ \A %)) (- n %)) (range (inc (* 2 n)))))