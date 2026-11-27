(defn slices
  "Returns all contiguous substrings of length n from the string s."
  [s n]
  (for [i (range (- (count s) (dec n)))]
    (subs s i (+ i n))))