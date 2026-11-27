(ns transpose)

(defn transpose
  "Returns the transposed version of the given string."
  [s]
  (let [rows (clojure.string/split-lines s)
        max-len (apply max (map count rows))
        padded-rows (map #(str % (apply str (repeat (- max-len (count %)) \space))) rows)
        transposed (apply map vector padded-rows)]
    (clojure.string/join \newline (map #(apply str %) transposed))))