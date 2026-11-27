(ns transpose)

(defn transpose
  "Returns the transposed version of the given string."
  [s]
  (let [lines (clojure.string/split-lines s)
        max-length (apply max (map count lines))
        padded-lines (map #(clojure.string/pad-right % max-length \space) lines)]
    (clojure.string/join "\n"
                         (apply map str (apply zipmap padded-lines)))))