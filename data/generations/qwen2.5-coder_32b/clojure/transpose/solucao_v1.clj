(ns transpose)

(defn transpose
  "Returns the transposed version of the given string."
  [s]
  (let [lines (clojure.string/split-lines s)
        max-len (apply max (map count lines))
        padded-lines (map #(str % (apply str (repeat (- max-len (count %)) " "))) lines)
        transposed (apply map vector padded-lines)]
    (clojure.string/join "\n" (map #(apply str %) transposed))))