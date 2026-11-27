(ns transpose)

(defn transpose
  "Returns the transposed version of the given string."
  [s]
  (let [rows (clojure.string/split s #"\n")
        max-length (apply max (map count rows))
        padded-rows (map #(str % (clojure.string/join (repeat (- max-length (count %)) " "))) rows)
        transposed (apply map str padded-rows)]
    (clojure.string/join "\n" transposed)))