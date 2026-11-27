(ns series)

(defn slices
  "Returns all contiguous substrings of length n from the string s."
  [s n]
  (if (or (<= n 0) (> n (count s)))
    []
    (let [len (count s)]
      (for [i (range 0 (- len n + 1))]
        (subs s i (+ i n))))))