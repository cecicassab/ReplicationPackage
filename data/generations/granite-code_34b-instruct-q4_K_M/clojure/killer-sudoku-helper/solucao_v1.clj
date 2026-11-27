(ns killer-sudoku-helper)

(defn combinations
  "Returns the valid combinations for a given cage."
  [cage]
  (let [digits (for [i (range 1 10)] i)
        possible-digits (remove (fn [x] (some #(= x %) cage)) digits)
        sum (Integer/parseInt (re-find #"\d+" cage))
        valid-combinations (filter #(= sum (reduce + %)) (partition 2 1 possible-digits))]
    valid-combinations))