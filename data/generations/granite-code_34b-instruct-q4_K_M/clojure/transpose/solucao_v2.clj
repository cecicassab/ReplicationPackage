(ns transpose)

(defn transpose
  "Returns the transposed version of the given string."
  [s]
  (apply map str s))