(defn transpose
  "Returns the transposed version of the given string."
  [s]
  (let [lines (clojure.string/split-lines s)
        max-len (apply max (map count lines))]
    (apply str (for [col (range max-len)]
                 (apply str (map #(if (>= (count %) col) (nth % col) " ") lines))))))