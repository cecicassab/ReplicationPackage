(ns series)

(defn slices
  "Returns all contiguous substrings of length n from the string s."
  [s n]
  (let [len (count s)]
    (if (or (> n len) (<= n 0))
      []
      (for [i (range 0 (len - n + 1))]
        (subs s i (+ i n)))))