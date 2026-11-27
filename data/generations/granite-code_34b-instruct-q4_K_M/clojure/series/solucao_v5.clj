(ns series)

(defn slices
  "Returns all contiguous substrings of length n from the string s."
  [s n]
  (let [s-len (count s)]
    (if (or (<= n 0)
            (> n s-len))
      '()
      (let [result (filter #(= n (count %)) (partition n 1 s))]
        (if (empty? result)
          '()
          (map #(apply str %) result))))))