(ns series)

(defn slices
  "Returns all contiguous substrings of length n from the string s."
  [s n]
  (let [s-len (count s)]
    (if (or (<= n 0) (> n s-len))
      []
      (let [s-vec (vec s)]
        (loop [i 0
               result []]
          (if (>= i (- s-len n 1))
            result
            (recur (inc i) (conj result (apply str (take n (drop i s-vec)))))))))))