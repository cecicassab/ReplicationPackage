(ns killer-sudoku-helper)

(defn combinations
  "Returns the valid combinations for a given cage."
  [cage]
  (let [digits (filter #(not= \- %) cage)
        sum (Integer/parseInt (re-find #"\d+" cage))]
    (for [i (range 10)
          j (range 10)
          :when (and (not= i j)
                     (not= (str i) (first digits))
                     (not= (str j) (first digits))
                     (= (+ i j) sum))]
      (str i j))))