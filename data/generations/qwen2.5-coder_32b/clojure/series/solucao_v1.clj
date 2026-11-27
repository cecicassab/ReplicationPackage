(ns series)

(defn slices
  "Returns all contiguous substrings of length n from the string s."
  [s n]
  (map #(subs s % (+ % n)) (range (- (count s) n -1 -1))))