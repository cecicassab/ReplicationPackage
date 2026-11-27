(ns series)

(defn slices
  "Returns all contiguous substrings of length n from the string s."
  [s n]
  (if (> n (count s))
    []
    (map #(apply str (subvec s % (+ % n))) (range (inc (- (count s) n))))))