(ns transpose)

(defn transpose
  "Returns the transposed version of the given string."
  [s]
  (let [lines (clojure.string/split-lines s)
        max-len (apply max (map count lines))
        padded-lines (map #(clojure.string/replace % #"$" (apply str (repeat (- max-len (count %)) " "))) lines)
        transposed (apply map str padded-lines)]
    (clojure.string/join "\n" transposed)))