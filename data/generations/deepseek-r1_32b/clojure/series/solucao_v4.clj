(ns series)

(defn slices
  "Returns all contiguous substrings of length n from the string s."
  [s n]
  (let [len (count s)]
    (if (or (<= n 0) (> n len))
      []
      (for [i (range 0 (inc (- len n)))]
        (subs s i (+ i n))))))