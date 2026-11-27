(ns series)

(defn slices
  "Returns all contiguous substrings of length n from the string s."
  [s n]
  (let [s-len (count s)]
    (if (or (<= s-len 0) (<= n 0) (> n s-len))
      '()
      (let [max-start (- s-len n)]
        (loop [start 0
               result []]
          (if (> start max-start)
            result
            (recur (inc start) (conj result (subs s start (+ start n))))))))))