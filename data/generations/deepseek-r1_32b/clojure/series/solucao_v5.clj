(ns series)

(defn slices
  "Returns all contiguous substrings of length n from the string s."
  [s n]
  (if (or (<= n 0) (> n (count s)))
    []
    (for [i (range 0 (+ 1 (- (count s) n)))]
      (subs s i (+ i n)))))