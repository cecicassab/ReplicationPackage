(ns series)

(defn slices
  "Returns all contiguous substrings of length n from the string s."
  [s n]
  (if (< (count s) n)
    []
    (map #(subs s % (+ % n)) (range 0 (- (count s) n)))))